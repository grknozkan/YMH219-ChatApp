using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ChatApp.Common.Enums;
using ChatApp.Common.Models;
using ChatApp.Common.Protocol;

namespace ChatApp.Server.Network
{
    /// <summary>
    /// TCP üzerinden gelen istemci bağlantılarını kabul eden, mesaj yönlendirmesini yapan
    /// ve oda durumunu yöneten ana sohbet sunucusu sınıfı.
    /// </summary>
    public class ChatServer
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly ConcurrentDictionary<string, ConnectedClient> _clients = new(StringComparer.OrdinalIgnoreCase);

        public bool IsRunning { get; private set; }
        public int Port { get; private set; } = 5000;

        // Olaylar (Event-Driven Architecture)
        public event Action<string, string>? OnLog; // (mesaj, logSeviyesi)
        public event Action<ClientInfo>? OnClientConnected;
        public event Action<ClientInfo>? OnClientDisconnected;
        public event Action<ChatMessage>? OnMessageReceived;
        public event Action<bool>? OnServerStateChanged;

        public IReadOnlyCollection<ClientInfo> ConnectedClients =>
            _clients.Values.Select(c => c.Info).ToList();

        /// <summary>
        /// Sunucuyu belirtilen port üzerinde başlatır ve gelen bağlantıları dinlemeye başlar.
        /// </summary>
        public async Task StartAsync(int port)
        {
            if (IsRunning) return;

            Port = port;
            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);

            try
            {
                _listener.Start();
                IsRunning = true;
                OnServerStateChanged?.Invoke(true);
                Log($"Sunucu {port} portunda başlatıldı. İstemci bağlantıları bekleniyor...", "INFO");

                // Arka planda istemci kabul döngüsü
                _ = AcceptClientsAsync(_cts.Token);
            }
            catch (Exception ex)
            {
                Log($"Sunucu başlatılırken hata oluştu: {ex.Message}", "ERROR");
                Stop();
                throw;
            }
        }

        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && IsRunning && _listener != null)
            {
                try
                {
                    TcpClient tcpClient = await _listener.AcceptTcpClientAsync(token).ConfigureAwait(false);
                    // Her istemciyi bağımsız bir arka plan görevinde ele alıyoruz
                    _ = HandleClientSessionAsync(tcpClient, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (IsRunning)
                    {
                        Log($"Bağlantı kabulünde hata: {ex.Message}", "WARN");
                    }
                }
            }
        }

        private async Task HandleClientSessionAsync(TcpClient tcpClient, CancellationToken serverToken)
        {
            string remoteEndpoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Bilinmiyor";
            string clientIp = "127.0.0.1";
            int clientPort = 0;

            if (tcpClient.Client.RemoteEndPoint is IPEndPoint ipEndPoint)
            {
                clientIp = ipEndPoint.Address.ToString();
                clientPort = ipEndPoint.Port;
            }

            Log($"Yeni gelen ham bağlantı: {remoteEndpoint}", "INFO");

            ConnectedClient? client = null;
            string? username = null;

            try
            {
                client = new ConnectedClient(tcpClient, clientIp, clientPort);

                // İlk paket LoginRequest olmalıdır
                string? firstLine = await client.ReadLineAsync(serverToken).ConfigureAwait(false);
                if (string.IsNullOrEmpty(firstLine))
                {
                    client.Close();
                    return;
                }

                ChatPacket? initialPacket = ChatPacket.FromJson(firstLine);
                if (initialPacket == null || initialPacket.Type != PacketType.LoginRequest)
                {
                    await client.SendPacketAsync(new ChatPacket(PacketType.LoginResponse, "Geçersiz el sıkışma isteği.")).ConfigureAwait(false);
                    client.Close();
                    return;
                }

                username = initialPacket.Sender?.Trim();

                // Kullanıcı adı geçerlilik kontrolleri
                if (string.IsNullOrWhiteSpace(username) || username.Length < 2 || username.Length > 20)
                {
                    await client.SendPacketAsync(new ChatPacket(PacketType.LoginResponse, "Kullanıcı adı 2 ile 20 karakter arasında olmalıdır.")).ConfigureAwait(false);
                    client.Close();
                    return;
                }

                if (_clients.ContainsKey(username))
                {
                    await client.SendPacketAsync(new ChatPacket(PacketType.LoginResponse, $"'{username}' kullanıcı adı şu anda başka bir istemci tarafından kullanılıyor.")).ConfigureAwait(false);
                    client.Close();
                    return;
                }

                // Başarılı giriş
                client.Info.Username = username;
                if (!_clients.TryAdd(username, client))
                {
                    await client.SendPacketAsync(new ChatPacket(PacketType.LoginResponse, "Sunucuya kaydedilirken çakışma oluştu.")).ConfigureAwait(false);
                    client.Close();
                    return;
                }

                // İstemciye onay paketi gönder
                await client.SendPacketAsync(new ChatPacket(PacketType.LoginResponse, "OK")).ConfigureAwait(false);

                Log($"İstemci bağlandı: {username} ({client.Info.FormattedEndpoint})", "CONNECT");
                OnClientConnected?.Invoke(client.Info);

                // Odaya katılım duyurusu
                await BroadcastSystemMessageAsync($"{username} sohbete katıldı.").ConfigureAwait(false);

                // Tüm istemcilere güncel kullanıcı listesini dağıt
                await BroadcastUserListAsync().ConfigureAwait(false);

                // İstemci mesaj dinleme döngüsü
                while (!serverToken.IsCancellationRequested && client.IsConnected)
                {
                    string? rawPacket = await client.ReadLineAsync(serverToken).ConfigureAwait(false);
                    if (rawPacket == null)
                    {
                        // İstemci soketi kapattı
                        break;
                    }

                    ChatPacket? packet = ChatPacket.FromJson(rawPacket);
                    if (packet == null) continue;

                    await ProcessPacketAsync(client, packet).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                if (username != null)
                {
                    Log($"İstemci oturum hatası [{username}]: {ex.Message}", "WARN");
                }
            }
            finally
            {
                if (username != null && _clients.TryRemove(username, out ConnectedClient? removedClient))
                {
                    removedClient.Close();
                    Log($"İstemci ayrıldı: {username}", "DISCONNECT");
                    OnClientDisconnected?.Invoke(removedClient.Info);

                    // Ayrılma duyurusu ve güncel liste
                    _ = BroadcastSystemMessageAsync($"{username} sohbetten ayrıldı.");
                    _ = BroadcastUserListAsync();
                }
                else if (client != null)
                {
                    client.Close();
                }
            }
        }

        private async Task ProcessPacketAsync(ConnectedClient senderClient, ChatPacket packet)
        {
            switch (packet.Type)
            {
                case PacketType.BroadcastMessage:
                    var chatMsg = new ChatMessage(senderClient.Info.Username, packet.Payload, MessageType.Normal)
                    {
                        Timestamp = packet.Timestamp
                    };
                    Log($"[Genel] {senderClient.Info.Username}: {packet.Payload}", "MSG");
                    OnMessageReceived?.Invoke(chatMsg);

                    // Tüm bağlı istemcilere dağıt
                    await BroadcastPacketAsync(packet).ConfigureAwait(false);
                    break;

                case PacketType.PrivateMessage:
                    string? targetUser = packet.Recipient;
                    if (string.IsNullOrEmpty(targetUser))
                    {
                        await senderClient.SendPacketAsync(new ChatPacket(PacketType.ServerNotice, "Hedef kullanıcı belirtilmedi.")).ConfigureAwait(false);
                        return;
                    }

                    if (_clients.TryGetValue(targetUser, out ConnectedClient? targetClient))
                    {
                        // Hedef istemciye gönder
                        await targetClient.SendPacketAsync(packet).ConfigureAwait(false);
                        
                        // Gönderen istemciye onay/yansıtma paketi gönder
                        await senderClient.SendPacketAsync(packet).ConfigureAwait(false);

                        var whisperMsg = new ChatMessage(senderClient.Info.Username, packet.Payload, MessageType.Whisper, targetUser)
                        {
                            Timestamp = packet.Timestamp
                        };
                        Log($"[Özel] {senderClient.Info.Username} -> {targetUser}: {packet.Payload}", "WHISPER");
                        OnMessageReceived?.Invoke(whisperMsg);
                    }
                    else
                    {
                        await senderClient.SendPacketAsync(new ChatPacket(PacketType.ServerNotice, $"'{targetUser}' kullanıcısı bulunamadı veya çevrimdışı.")).ConfigureAwait(false);
                    }
                    break;

                case PacketType.Disconnect:
                    // Döngü finally bloğunda temizlenecek
                    senderClient.Close();
                    break;
            }
        }

        /// <summary>
        /// Odadaki tüm bağlı istemcilere bir veri paketi gönderir.
        /// </summary>
        public async Task BroadcastPacketAsync(ChatPacket packet, string? exceptUsername = null)
        {
            var tasks = _clients.Values
                .Where(c => exceptUsername == null || !string.Equals(c.Info.Username, exceptUsername, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.SendPacketAsync(packet));

            await Task.WhenAll(tasks).ConfigureAwait(false);
        }

        /// <summary>
        /// Odadaki herkese sistem mesajı iletir.
        /// </summary>
        public async Task BroadcastSystemMessageAsync(string message)
        {
            var packet = new ChatPacket(PacketType.BroadcastMessage, message, "SİSTEM")
            {
                Timestamp = DateTime.Now
            };

            var chatMsg = new ChatMessage("SİSTEM", message, MessageType.System);
            OnMessageReceived?.Invoke(chatMsg);

            await BroadcastPacketAsync(packet).ConfigureAwait(false);
        }

        /// <summary>
        /// Sunucu yöneticisinin tüm istemcilere duyuru göndermesini sağlar.
        /// </summary>
        public async Task BroadcastServerNoticeAsync(string noticeText)
        {
            if (string.IsNullOrWhiteSpace(noticeText)) return;

            string fullMessage = $"[DUYURU] {noticeText}";
            var packet = new ChatPacket(PacketType.ServerNotice, fullMessage, "YÖNETİCİ");
            Log(fullMessage, "NOTICE");

            var chatMsg = new ChatMessage("YÖNETİCİ", noticeText, MessageType.Info);
            OnMessageReceived?.Invoke(chatMsg);

            await BroadcastPacketAsync(packet).ConfigureAwait(false);
        }

        /// <summary>
        /// Odadaki tüm istemcilere mevcut çevrimiçi kullanıcı listesini JSON olarak iletir.
        /// </summary>
        public async Task BroadcastUserListAsync()
        {
            var userList = _clients.Keys.OrderBy(u => u).ToList();
            string jsonPayload = JsonSerializer.Serialize(userList);
            var packet = new ChatPacket(PacketType.UserList, jsonPayload, "SİSTEM");

            await BroadcastPacketAsync(packet).ConfigureAwait(false);
        }

        /// <summary>
        /// Belirli bir kullanıcıyı sunucudan atar (Kick).
        /// </summary>
        public async Task<bool> KickClientAsync(string username, string reason = "Sunucu yöneticisi tarafından bağlantınız kesildi.")
        {
            if (_clients.TryGetValue(username, out ConnectedClient? client))
            {
                var kickPacket = new ChatPacket(PacketType.Kick, reason, "YÖNETİCİ");
                await client.SendPacketAsync(kickPacket).ConfigureAwait(false);
                client.Close();
                Log($"İstemci atıldı (Kick): {username} (Sebep: {reason})", "WARN");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Sunucuyu güvenli şekilde durdurur ve tüm bağlı istemcilerin bağlantısını keser.
        /// </summary>
        public void Stop()
        {
            if (!IsRunning) return;

            IsRunning = false;
            Log("Sunucu durduruluyor, istemcilere bilgi veriliyor...", "INFO");

            try
            {
                var shutdownPacket = new ChatPacket(PacketType.ServerNotice, "Sunucu kapatıldı.");
                foreach (var client in _clients.Values)
                {
                    try
                    {
                        client.SendPacketAsync(shutdownPacket).GetAwaiter().GetResult();
                        client.Close();
                    }
                    catch { }
                }
            }
            catch { }

            _clients.Clear();

            try
            {
                _cts?.Cancel();
            }
            catch { }

            try
            {
                _listener?.Stop();
            }
            catch { }

            _listener = null;
            OnServerStateChanged?.Invoke(false);
            Log("Sunucu tamamen durduruldu.", "INFO");
        }

        private void Log(string message, string level)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] [{level}] {message}", level);
        }
    }
}
