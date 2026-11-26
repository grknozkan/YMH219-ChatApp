using System;
using System.Text.Json;
using ChatApp.Common.Enums;

namespace ChatApp.Common.Protocol
{
    /// <summary>
    /// İstemci ve sunucu arasında ağ üzerinden iletilen standart veri paketi.
    /// JSON formatında serileştirilerek TCP akışı üzerinden taşınır.
    /// </summary>
    public class ChatPacket
    {
        public PacketType Type { get; set; }
        public string Sender { get; set; } = string.Empty;
        public string? Recipient { get; set; }
        public string Payload { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public ChatPacket() { }

        public ChatPacket(PacketType type, string payload, string sender = "", string? recipient = null)
        {
            Type = type;
            Payload = payload;
            Sender = sender;
            Recipient = recipient;
            Timestamp = DateTime.Now;
        }

        /// <summary>
        /// Paketi ağ üzerinden iletilebilir JSON dizesine dönüştürür.
        /// </summary>
        public string ToJson()
        {
            return JsonSerializer.Serialize(this);
        }

        /// <summary>
        /// JSON dizesini ChatPacket nesnesine dönüştürür.
        /// </summary>
        public static ChatPacket? FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<ChatPacket>(json);
            }
            catch
            {
                return null;
            }
        }
    }
}
