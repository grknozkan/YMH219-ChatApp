using System;
using ChatApp.Common.Enums;

namespace ChatApp.Common.Models
{
    /// <summary>
    /// Bir sohbet mesajını ve tüm meta verilerini temsil eden sınıf.
    /// </summary>
    public class ChatMessage
    {
        public string Sender { get; set; } = string.Empty;
        public string? Receiver { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public MessageType Type { get; set; } = MessageType.Normal;

        public ChatMessage() { }

        public ChatMessage(string sender, string content, MessageType type = MessageType.Normal, string? receiver = null)
        {
            Sender = sender;
            Content = content;
            Type = type;
            Receiver = receiver;
            Timestamp = DateTime.Now;
        }

        /// <summary>
        /// Arayüzde listelemek için saat bilgisiyle biçimlendirilmiş metin döner.
        /// </summary>
        public string FormattedDisplay
        {
            get
            {
                string timeStr = Timestamp.ToString("HH:mm:ss");
                return Type switch
                {
                    MessageType.Whisper => $"[{timeStr}] [ÖZEL] {Sender} -> {Receiver}: {Content}",
                    MessageType.System => $"[{timeStr}] [SİSTEM] {Content}",
                    MessageType.Info => $"[{timeStr}] [BİLGİ] {Content}",
                    MessageType.Error => $"[{timeStr}] [HATA] {Content}",
                    _ => $"[{timeStr}] {Sender}: {Content}"
                };
            }
        }

        public override string ToString() => FormattedDisplay;
    }
}
