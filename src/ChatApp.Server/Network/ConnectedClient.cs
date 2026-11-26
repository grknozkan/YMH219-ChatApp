using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ChatApp.Common.Models;
using ChatApp.Common.Protocol;

namespace ChatApp.Server.Network
{
    /// <summary>
    /// Sunucuya bağlı her bir TCP istemcisinin soket, veri akışı ve oturum bilgilerini yönetir.
    /// </summary>
    public class ConnectedClient : IDisposable
    {
        private readonly TcpClient _tcpClient;
        private readonly NetworkStream _stream;
        private readonly StreamReader _reader;
        private readonly StreamWriter _writer;
        private readonly SemaphoreSlim _writeLock = new(1, 1);
        private bool _isDisposed;

        public ClientInfo Info { get; }

        public bool IsConnected => _tcpClient.Connected && !_isDisposed;

        public ConnectedClient(TcpClient tcpClient, string initialIp, int initialPort)
        {
            _tcpClient = tcpClient ?? throw new ArgumentNullException(nameof(tcpClient));
            _stream = _tcpClient.GetStream();
            
            // UTF-8 kodlama ile okuma ve yazma akışları
            _reader = new StreamReader(_stream, Encoding.UTF8);
            _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };

            Info = new ClientInfo
            {
                IpAddress = initialIp,
                Port = initialPort,
                ConnectedAt = DateTime.Now
            };
        }

        /// <summary>
        /// İstemci soketinden bir satırlık veri (JSON paketi) okur.
        /// </summary>
        public async Task<string?> ReadLineAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed) return null;

            try
            {
                return await _reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// İstemciye iş parçacığı güvenli (thread-safe) şekilde bir ChatPacket gönderir.
        /// </summary>
        public async Task<bool> SendPacketAsync(ChatPacket packet)
        {
            if (!IsConnected || _isDisposed)
                return false;

            await _writeLock.WaitAsync().ConfigureAwait(false);
            try
            {
                string json = packet.ToJson();
                await _writer.WriteLineAsync(json).ConfigureAwait(false);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        /// <summary>
        /// İstemci bağlantısını temiz bir şekilde sonlandırır ve kaynakları serbest bırakır.
        /// </summary>
        public void Close()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            try { _writer.Dispose(); } catch { }
            try { _reader.Dispose(); } catch { }
            try { _stream.Dispose(); } catch { }
            try { _tcpClient.Close(); } catch { }
            try { _writeLock.Dispose(); } catch { }
        }

        public void Dispose()
        {
            Close();
            GC.SuppressFinalize(this);
        }
    }
}
