using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ChatApp.Common.Enums;
using ChatApp.Common.Models;
using ChatApp.Common.Protocol;

namespace ChatApp.Client.Network
{
    /// <summary>
    /// Sunucuya TCP/IP ile bağlanan, mesajlaşma protokolünü işleten
    /// ve gelen verileri asenkron olarak dinleyen istemci ağ sınıfı.
    /// </summary>
    public class ChatClient : IDisposable
    {
        private TcpClient? _tcpClient;
        private NetworkStream? _stream;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private CancellationTokenSource? _cts;
        private readonly SemaphoreSlim _writeLock = new(1, 1);
        private bool _isDisposed;

        public bool IsConnected => _tcpClient != null && _tcpClient.Connected && !_isDisposed;
        public string Username { get; private set; } = string.Empty;
        public string ServerIp { get; private set; } = "127.0.0.1";
        public int ServerPort { get; private set; } = 5000;

        // Olaylar (UI güncellemeleri için)
        public event Action<ChatMessage>? OnMessageReceived;
        public event Action<List<string>>? OnUserListUpdated;
        public event Action<bool, string>? OnConnectionStateChanged; // (isSuccess, mesaj)
        public event Action<string>? OnErrorOccurred;
        public event Action<string>? OnKicked;

        /// <summary>
        /// Belirtilen IP, port ve kullanıcı adı ile sunucuya asenkron olarak bağlanır.
        /// </summary>
        public async Task<bool> ConnectAsync(string ip, int port, string username)
        {
            if (IsConnected)
            {
                throw new InvalidOperationException("Zaten aktif bir bağlantı mevcut.");
            }

            if (string.IsNullOrWhiteSpace(username) || username.Trim().Length < 2)
            {
                throw new ArgumentException("Kullanıcı adı en az 2 karakter olmalıdır.", nameof(username));
            }

            Username = username.Trim();
            ServerIp = ip.Trim();
            ServerPort = port;
            _cts = new CancellationTokenSource();
            _isDisposed = false;

            try
            {
                _tcpClient = new TcpClient();

                // 5 saniye zaman aşımı ile bağlanma denemesi
                using var connectCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await _tcpClient.ConnectAsync(ServerIp, ServerPort, connectCts.Token).ConfigureAwait(false);

                _stream = _tcpClient.GetStream();
                _reader = new StreamReader(_stream, Encoding.UTF8);
                _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };

                // Sunucuya el sıkışma (LoginRequest) paketi gönder
                var loginPacket = new ChatPacket(PacketType.LoginRequest, string.Empty, Username);
                string jsonLogin = loginPacket.ToJson();
                await _writer.WriteLineAsync(jsonLogin).ConfigureAwait(false);

                // Sunucudan LoginResponse bekle (3 saniye zaman aşımı)
                using var responseCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                string? responseLine = await _reader.ReadLineAsync(responseCts.Token).ConfigureAwait(false);

                if (string.IsNullOrEmpty(responseLine))
                {
                    throw new IOException("Sunucudan el sıkışma yanıtı alınamadı.");
                }

                ChatPacket? responsePacket = ChatPacket.FromJson(responseLine);
                if (responsePacket == null || responsePacket.Type != PacketType.LoginResponse)
                {
                    throw new IOException("Sunucudan geçersiz el sıkışma yanıtı alındı.");
                }

                if (responsePacket.Payload != "OK")
                {
                    // Sunucu kullanıcı adını reddetti veya başka bir hata bildirdi
                    Close();
                    OnErrorOccurred?.Invoke(responsePacket.Payload);
                    return false;
                }

                // Bağlantı başarılı!
                OnConnectionStateChanged?.Invoke(true, "Sunucuya başarıyla bağlanıldı.");

                // Arka planda gelen mesajları dinleme döngüsünü başlat
                _ = ReceiveLoopAsync(_cts.Token);
                return true;
            }
            catch (SocketException ex)
            {
                Close();
                string errorMsg = $"Sunucuya bağlanılamadı ({ServerIp}:{ServerPort}). Lütfen sunucunun açık olduğundan ve ağ adresinin doğruluğundan emin olun. ({ex.SocketErrorCode})";
                OnErrorOccurred?.Invoke(errorMsg);
                return false;
            }
            catch (OperationCanceledException)
            {
                Close();
                OnErrorOccurred?.Invoke("Sunucuya bağlanma isteği zaman aşımına uğradı.");
                return false;
            }
            catch (Exception ex)
            {
                Close();
                OnErrorOccurred?.Invoke($"Bağlantı hatası: {ex.Message}");
                return false;
            }
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && IsConnected && _reader != null)
                {
                    string? line = await _reader.ReadLineAsync(token).ConfigureAwait(false);
                    if (line == null)
                    {
                        // Sunucu bağlantıyı sonlandırdı
                        break;
                    }

                    ChatPacket? packet = ChatPacket.FromJson(line);
                    if (packet == null) continue;

                    ProcessReceivedPacket(packet);
                }
            }
            catch (OperationCanceledException)
            {
                // Normal çıkış
            }
            catch (Exception ex)
            {
                if (!_isDisposed)
                {
                    OnErrorOccurred?.Invoke($"Ağ veri okuma hatası: {ex.Message}");
                }
            }
            finally
            {
                bool wasConnected = IsConnected;
                Close();

                if (wasConnected)
                {
                    OnConnectionStateChanged?.Invoke(false, "Sunucu ile olan bağlantı kesildi.");
                }
            }
        }

        private void ProcessReceivedPacket(ChatPacket packet)
        {
            switch (packet.Type)
            {
                case PacketType.BroadcastMessage:
                    var broadcastMsg = new ChatMessage(packet.Sender, packet.Payload,
                        packet.Sender == "SİSTEM" ? MessageType.System : MessageType.Normal)
                    {
                        Timestamp = packet.Timestamp
                    };
                    OnMessageReceived?.Invoke(broadcastMsg);
                    break;

                case PacketType.PrivateMessage:
                    var whisperMsg = new ChatMessage(packet.Sender, packet.Payload, MessageType.Whisper, packet.Recipient)
                    {
                        Timestamp = packet.Timestamp
                    };
                    OnMessageReceived?.Invoke(whisperMsg);
                    break;

                case PacketType.UserList:
                    try
                    {
                        var users = JsonSerializer.Deserialize<List<string>>(packet.Payload);
                        if (users != null)
                        {
                            OnUserListUpdated?.Invoke(users);
                        }
                    }
                    catch { }
                    break;

                case PacketType.ServerNotice:
                    var noticeMsg = new ChatMessage("YÖNETİCİ", packet.Payload, MessageType.Info)
                    {
                        Timestamp = packet.Timestamp
                    };
                    OnMessageReceived?.Invoke(noticeMsg);
                    break;

                case PacketType.Kick:
                    OnKicked?.Invoke(packet.Payload);
                    Close();
                    break;
            }
        }

        /// <summary>
        /// Genel odaya (herkese) mesaj gönderir.
        /// </summary>
        public async Task<bool> SendBroadcastMessageAsync(string message)
        {
            if (!IsConnected || string.IsNullOrWhiteSpace(message))
                return false;

            var packet = new ChatPacket(PacketType.BroadcastMessage, message.Trim(), Username);
            return await SendPacketInternalAsync(packet).ConfigureAwait(false);
        }

        /// <summary>
        /// Belirli bir kullanıcıya özel (fısıltı) mesaj gönderir.
        /// </summary>
        public async Task<bool> SendPrivateMessageAsync(string targetUser, string message)
        {
            if (!IsConnected || string.IsNullOrWhiteSpace(targetUser) || string.IsNullOrWhiteSpace(message))
                return false;

            var packet = new ChatPacket(PacketType.PrivateMessage, message.Trim(), Username, targetUser.Trim());
            return await SendPacketInternalAsync(packet).ConfigureAwait(false);
        }

        private async Task<bool> SendPacketInternalAsync(ChatPacket packet)
        {
            if (!IsConnected || _writer == null || _isDisposed)
                return false;

            await _writeLock.WaitAsync().ConfigureAwait(false);
            try
            {
                string json = packet.ToJson();
                await _writer.WriteLineAsync(json).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                OnErrorOccurred?.Invoke($"Mesaj gönderilirken hata oluştu: {ex.Message}");
                return false;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        /// <summary>
        /// Sunucuya temiz bir çıkış paketi göndererek bağlantıyı kapatır.
        /// </summary>
        public async Task DisconnectAsync()
        {
            if (!IsConnected) return;

            try
            {
                var disconnectPacket = new ChatPacket(PacketType.Disconnect, string.Empty, Username);
                await SendPacketInternalAsync(disconnectPacket).ConfigureAwait(false);
            }
            catch { }
            finally
            {
                Close();
                OnConnectionStateChanged?.Invoke(false, "Bağlantı kullanıcı tarafından sonlandırıldı.");
            }
        }

        /// <summary>
        /// Soket ve akış kaynaklarını serbest bırakır.
        /// </summary>
        public void Close()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            try { _cts?.Cancel(); } catch { }
            try { _writer?.Dispose(); } catch { }
            try { _reader?.Dispose(); } catch { }
            try { _stream?.Dispose(); } catch { }
            try { _tcpClient?.Close(); } catch { }
            try { _writeLock.Dispose(); } catch { }

            _writer = null;
            _reader = null;
            _stream = null;
            _tcpClient = null;
        }

        public void Dispose()
        {
            Close();
            GC.SuppressFinalize(this);
        }
    }
}
