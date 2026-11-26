namespace ChatApp.Common.Enums
{
    /// <summary>
    /// Ağ üzerinden iletilen paketlerin işlevini tanımlar.
    /// </summary>
    public enum PacketType
    {
        /// <summary>
        /// İstemcinin kullanıcı adı ile giriş yapma isteği.
        /// </summary>
        LoginRequest,

        /// <summary>
        /// Sunucunun giriş talebine verdiği olumlu/olumsuz yanıt.
        /// </summary>
        LoginResponse,

        /// <summary>
        /// Tüm bağlı kullanıcılara iletilecek genel mesaj.
        /// </summary>
        BroadcastMessage,

        /// <summary>
        /// Tek bir kullanıcıya iletilecek özel fısıltı mesajı.
        /// </summary>
        PrivateMessage,

        /// <summary>
        /// Sunucudaki aktif kullanıcıların listesi paketi.
        /// </summary>
        UserList,

        /// <summary>
        /// Sunucu yöneticisinin herkese ilettiği sistem bildirimi.
        /// </summary>
        ServerNotice,

        /// <summary>
        /// İstemcinin bağlantıyı sonlandırma bildirimi.
        /// </summary>
        Disconnect,

        /// <summary>
        /// Sunucunun istemciyi sohbetten atma komutu.
        /// </summary>
        Kick
    }
}
