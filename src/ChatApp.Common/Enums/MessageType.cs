namespace ChatApp.Common.Enums
{
    /// <summary>
    /// Sohbet mesajının türünü belirtir.
    /// </summary>
    public enum MessageType
    {
        /// <summary>
        /// Genel odaya gönderilen standart mesaj.
        /// </summary>
        Normal,

        /// <summary>
        /// Yalnızca belirli bir kullanıcıya gönderilen özel mesaj (fısıltı).
        /// </summary>
        Whisper,

        /// <summary>
        /// Kullanıcı giriş/çıkış veya durum bildiren sistem mesajı.
        /// </summary>
        System,

        /// <summary>
        /// İstemci içi bilgilendirme mesajı.
        /// </summary>
        Info,

        /// <summary>
        /// Hata bildirimi.
        /// </summary>
        Error
    }
}
