using System;

namespace ChatApp.Common.Models
{
    /// <summary>
    /// Sunucuya bağlı bir istemcinin temel bağlantı ve kullanıcı bilgilerini tutan sınıf.
    /// </summary>
    public class ClientInfo
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Username { get; set; } = string.Empty;
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; }
        public DateTime ConnectedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// İstemcinin ne kadar süredir bağlı olduğunu hesaplar.
        /// </summary>
        public TimeSpan ConnectedDuration => DateTime.Now - ConnectedAt;

        public string FormattedEndpoint => $"{IpAddress}:{Port}";

        public override string ToString() => $"{Username} ({FormattedEndpoint})";
    }
}
