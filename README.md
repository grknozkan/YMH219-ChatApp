# YMH219-ChatApp — İstemci-Sunucu Chat Uygulaması

> **Nesne Tabanlı Programlama (YMH 219) — 5. Ödev**  
> Çoklu İstemci Destekli, Asenkron TCP/IP Soket Tabanlı Masaüstü Sohbet Sistemi

---

## 👨‍🎓 Öğrenci Bilgileri

- **Adı Soyadı:** Gürkan Özkan
- **Öğrenci Numarası:** *(Öğrenci Numaranızı Buraya Ekleyiniz)*
- **GitHub Kullanıcı Adı:** [@grknozkan](https://github.com/grknozkan)
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
- **Teslim Tarihi:** 30 Kasım 2026

---

## 📌 Proje Amacı ve Açıklama

Bu proje, C# ve .NET Windows Forms ortamında nesne tabanlı programlama (OOP) ve ağ programlama ilkeleri kullanılarak geliştirilmiş çok kullanıcılı bir **İstemci-Sunucu (Client-Server) Chat Uygulaması**dır.

Uygulama, yerel makinede (localhost) veya aynı yerel alan ağındaki (LAN) farklı bilgisayarlar arasında TCP/IP soket haberleşmesi üzerinden güvenli, kesintisiz ve eş zamanlı metin tabanlı mesajlaşma sağlar. Sunucu tarafı çoklu istemci bağlantılarını eş zamanlı olarak yönetebilir, istemcileri listeleyebilir, sistem loglarını tutabilir ve yönetici duyuruları yapabilir. İstemci tarafı ise odaya katılım, genel sohbet, fısıltı (özel mesaj) gönderme ve sohbet geçmişini dosyaya kaydetme işlevlerini barındırır.

---

## 🛠 Kullanılan Teknolojiler ve Kütüphaneler

- **Geliştirme Ortamı:** Visual Studio 2022 / VS Code / .NET CLI
- **Programlama Dili:** C# 12 / C# 13
- **Hedef Çatı (.NET Framework):** .NET 10.0-windows / .NET 8.0-windows (C# Windows Forms)
- **Ağ Programlama Kütüphaneleri:**
  - `System.Net.Sockets.TcpListener` (Sunucu dinleme ve bağlantı kabulü)
  - `System.Net.Sockets.TcpClient` (İstemci soket bağlantısı)
  - `System.Net.Sockets.NetworkStream` (Ağ veri akışı yönetimi)
  - `System.IO.StreamReader` / `System.IO.StreamWriter` (UTF-8 formatında satır bazlı mesaj okuma/yazma)
- **Veri Serileştirme:** `System.Text.Json` (Hafif ve güvenli JSON paketleme)
- **Eş Zamanlılık ve Asenkronluk:**
  - `async` / `await` yapısı (Arayüz donmalarını önleyen asenkron soket I/O)
  - `System.Threading.CancellationTokenSource` (Güvenli oturum kapatma)
  - `System.Threading.SemaphoreSlim` (Eş zamanlı soket yazma çakışmalarını önleyen kilit mekanizması)
  - `System.Collections.Concurrent.ConcurrentDictionary` (İş parçacığı güvenli istemci oturum deposu)
- **Harici Bağımlılık (NuGet):** Harici üçüncü taraf bağımlılık bulunmamaktadır; projenin taşınabilirliğini ve derlenebilirliğini en üst seviyede tutmak amacıyla tamamen standart .NET BCL sınıfları kullanılmıştır.

---

## 🏗 Proje Mimarisi ve Çözüm Yapısı

Proje, katmanlı ve temiz nesne tabanlı tasarım ilkelerine (Clean OOP & Separation of Concerns) uygun olarak 4 alt projeden oluşmaktadır:

```text
YMH219-ChatApp/
├── YMH219-ChatApp.sln         # Visual Studio Çözüm Dosyası
├── YMH219-ChatApp.slnx        # Modern XML Çözüm Dosyası
├── .gitignore                 # Visual Studio standart derleme kalıntıları filtresi
├── README.md                  # Proje dokümantasyonu ve kullanım kılavuzu
├── screenshots/               # Arayüz ekran görüntüleri
│   ├── server_ui.png          # Sunucu yönetim paneli ekran görüntüsü
│   ├── client_ui.png          # İstemci sohbet ekranı görüntüsü
│   └── launcher_ui.png        # Başlatıcı gösterge paneli görüntüsü
├── scripts/                   # Hızlı derleme ve çalıştırma betikleri (.bat)
│   ├── build.bat
│   ├── run_launcher.bat
│   ├── run_server.bat
│   └── run_client.bat
└── src/
    ├── ChatApp.Common/        # Paylaşılan Ortak Sınıf Kitaplığı (Class Library)
    │   ├── Enums/
    │   │   ├── MessageType.cs # Normal, Whisper, System, Info, Error
    │   │   └── PacketType.cs  # Login, Broadcast, Private, UserList, Disconnect, Kick
    │   ├── Models/
    │   │   ├── ChatMessage.cs # Mesaj meta verileri, zaman damgası ve formatlama
    │   │   └── ClientInfo.cs  # İstemci IP, port, kullanıcı adı ve süre bilgileri
    │   └── Protocol/
    │       └── ChatPacket.cs  # Ağ üzerinden aktarılan JSON paket şablonu
    ├── ChatApp.Server/        # Sunucu Masaüstü Uygulaması (Windows Forms)
    │   ├── Network/
    │   │   ├── ConnectedClient.cs # İstemci oturumu, akış ve soket sarıcısı
    │   │   └── ChatServer.cs      # TcpListener ve çoklu istemci yönlendirme motoru
    │   └── Forms/
    │       ├── ServerMainForm.cs
    │       └── ServerMainForm.Designer.cs
    ├── ChatApp.Client/        # İstemci Masaüstü Uygulaması (Windows Forms)
    │   ├── Network/
    │   │   └── ChatClient.cs      # TcpClient dinleme döngüsü ve olay yönetimi
    │   └── Forms/
    │       ├── ClientMainForm.cs
    │       └── ClientMainForm.Designer.cs
    └── ChatApp.Launcher/      # Tek Tıkla Çoklu Test Başlatıcısı (Windows Forms)
        └── Forms/
            ├── LauncherMainForm.cs
            └── LauncherMainForm.Designer.cs
```

---

## 🚀 Kurulum ve Çalıştırma Adımları

Projeyi herhangi bir Windows makinesinde çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

### 1. Yöntem: Visual Studio ile Çalıştırma (Önerilen)
1. `YMH219-ChatApp.sln` dosyasını Visual Studio 2022 veya daha yeni bir sürüm ile açın.
2. Üst menüden **Build > Build Solution** (`Ctrl + Shift + B`) seçerek tüm projeleri derleyin.
3. Solution Explorer üzerinden `ChatApp.Launcher` veya `ChatApp.Server` projesine sağ tıklayıp **Set as Startup Project** deyin ve `F5` tuşu ile başlatın.
4. Birden fazla istemciyi aynı anda başlatmak için `ChatApp.Launcher` üzerindeki **"⚡ Hızlı Test Modu"** butonunu kullanabilir veya Solution Explorer'dan `ChatApp.Client` projesine sağ tıklayıp **Debug > Start New Instance** seçeneği ile dilediğiniz kadar istemci açabilirsiniz.

### 2. Yöntem: .NET CLI ile Komut Satırından Çalıştırma
Proje kök dizininde bir PowerShell veya Komut İstemi (CMD) açarak:

```powershell
# 1. Çözümü derleyin
dotnet build YMH219-ChatApp.sln

# 2. Başlatıcıyı çalıştırın (Sunucu ve İstemcileri tek ekrandan açmak için):
dotnet run --project src/ChatApp.Launcher

# VEYA bağımsız olarak Sunucu ve İstemcileri ayrı pencerelerde çalıştırın:
dotnet run --project src/ChatApp.Server
dotnet run --project src/ChatApp.Client
```

### 3. Yöntem: Hazır Betikler ile (.bat)
`scripts/` klasöründeki dosyaları çift tıklayarak çalıştırabilirsiniz:
- `scripts/build.bat`: Projeyi Release modunda derler.
- `scripts/run_launcher.bat`: Başlatıcı panelini açar.
- `scripts/run_server.bat`: Doğrudan sunucu penceresini açar.
- `scripts/run_client.bat`: Doğrudan istemci sohbet penceresini açar.

---

## ✨ Uygulamanın Temel ve İsteğe Bağlı Özellikleri

### 1. Asgari Uygulama Gereksinimleri (Föyde İstenenler)
- [x] **Aynı Bilgisayarda / Yerel Ağda Çalışma:** Sunucu ve birden fazla istemci aynı makinede (`127.0.0.1`) veya yerel ağdaki farklı IP adresleri üzerinden haberleşebilir.
- [x] **Kullanıcı Adı ile Bağlantı:** İstemci sunucuya bağlanırken benzersiz bir kullanıcı adı belirtir. Sunucu, mükerrer veya geçersiz kullanıcı adlarını kontrol eder.
- [x] **Zaman Bilgisiyle Mesaj Gösterimi:** Gönderilen ve alınan tüm mesajlar arayüzde `[HH:mm:ss]` saat formatıyla ve renk kodlu olarak gösterilir.
- [x] **Temel İşlev Butonları:** "Bağlan", "Mesaj Gönder" ve "Bağlantıyı Kes" işlevleri arayüzde açıkça kontrol edilir.
- [x] **Hata Yönetimi ve Dayanıklılık:** Ağ kopması, geçersiz port veya sunucunun kapalı olması durumlarında uygulama aniden çökmez; kullanıcı dostu `MessageBox` ve durum çubuğu bildirimleri ile kullanıcı uyarılır.
- [x] **Sunucu Tarafında İstemci Listeleme:** Sunucu arayüzündeki `ListView` üzerinde bağlı tüm istemcilerin Kullanıcı Adı, IP Adresi, Bağlantı Portu ve Giriş Zamanı ayrı sütunlarda anlık olarak listelenir.

### 2. İsteğe Bağlı Geliştirmeler (Ek Puan Kapsamında)
- [x] **Birden Fazla İstemcinin Aynı Odaya Katılması:** Sunucu `ConcurrentDictionary` koleksiyonunda tüm aktif istemcileri tutar ve yeni mesajları tüm odaya anında asenkron olarak dağıtır (Broadcast).
- [x] **Özel Mesaj (Whisper / Fısıltı):** 
  - İstemci arayüzündeki "Kime" açılır kutusundan belirli bir kullanıcı seçilerek,
  - Çevrimiçi kullanıcılar listesinden kullanıcı adına çift tıklanarak,
  - Veya sohbet kutusuna `/msg <kullanıcı_adı> <mesaj>` ya da `/w <kullanıcı_adı> <mesaj>` komutu yazılarak yalnızca seçili kullanıcıya özel mesaj gönderilebilir.
- [x] **Mesaj Geçmişinin Dosyaya Kaydedilmesi:** İstemci ekranındaki **"💾 Sohbeti Kaydet (.txt)"** butonu ile tüm konuşma geçmişi tarih ve saat damgalarıyla birlikte yerel bir metin dosyasına dışa aktarılabilir.
- [x] **İstemciyi Sunucudan Atma (Kick):** Sunucu yöneticisi bağlı istemciler listesinden dilediği kullanıcıyı seçip **"Seçili İstemciyi At (Kick)"** butonuyla odadan uzaklaştırabilir.
- [x] **Yönetici Genel Duyurusu (Server Notice):** Sunucu yöneticisi alt panelden tüm bağlı kullanıcılara sarı/turuncu vurgulu sistem duyurusu yayınlayabilir.
- [x] **Çoklu Test Başlatıcı (Launcher):** Tek tıkla 1 sunucu ve 2 istemciyi ekranda düzenli pencereler halinde açarak testi son derece pratikleştiren gösterge paneli.

---

## 📸 Ekran Görüntüleri

### 1. Sunucu Yönetim Paneli (`ChatApp.Server`)
Sunucu başlatıldığında dinlenen port, bağlı istemcilerin detaylı tablosu (Kullanıcı Adı, IP, Port, Bağlantı Saati), renkli olay logları ve yönetici duyuru alanı:

![Sunucu Yönetim Paneli](screenshots/server_ui.png)

---

### 2. İstemci Sohbet Uygulaması (`ChatApp.Client`)
İstemcinin bağlantı durumu (yeşil rozet), çevrimiçi kullanıcılar listesi, renkli mesaj akışı, zaman damgaları ve özel mesaj (fısıltı) gösterimi:

![İstemci Sohbet Ekranı](screenshots/client_ui.png)

---

### 3. Çoklu Test Başlatıcı Paneli (`ChatApp.Launcher`)
Ödevi değerlendiren öğretim görevlisinin tek tıkla sunucu ve istemcileri başlatabilmesini sağlayan gösterge paneli:

![Başlatıcı Paneli](screenshots/launcher_ui.png)

---

## 🔒 Güvenlik, Hata Yönetimi ve İstisna Kontrolleri

1. **Port Çakışması Kontrolü:** Sunucu başlatılırken belirtilen port başka bir uygulama tarafından kullanılıyorsa uygulama kilitlenmez; kullanıcıya portun kullanımda olduğuna dair açıklayıcı hata mesajı sunulur.
2. **Kullanıcı Adı Doğrulaması:** Boş, 2 karakterden kısa veya şu anda odada aktif olan bir kullanıcı adı girilirse bağlantı isteği sunucu tarafından gerekçesiyle birlikte reddedilir.
3. **Beklenmedik Bağlantı Kopmaları:** İstemci penceresi aniden kapatıldığında sunucu `IOException` veya `SocketException` hatası almadan durumu algılar, ilgili istemciyi listeden çıkarır ve diğer kullanıcılara `"X sohbetten ayrıldı"` bilgisini iletir.
4. **Thread-Safe Arayüz Güncellemeleri:** Arka planda asenkron çalışan soket dinleme görevleri (`Task`), Windows Forms arayüz kontrollerine erişirken `InvokeRequired` ve `BeginInvoke` denetimlerini kullanarak GUI iş parçacığı çakışmalarını (Cross-Thread Exception) tamamen engeller.
5. **Kilit (Lock) Yönetimi:** İstemciye ve sunucuya veri yazılırken `SemaphoreSlim` kullanılarak aynı ağ akışına (`NetworkStream`) aynı anda birden fazla iş parçacığının yazması ve verinin bozulması engellenir.

---

## 📝 Bilinen Sınırlamalar ve Gelecek Geliştirme Notları

- **Şifreleme (SSL/TLS):** Mevcut sürüm yerel ağ ve eğitim amaçlı tasarlandığından şifrelenmemiş düz metin TCP/IP protokolü kullanmaktadır. İleride `SslStream` entegrasyonu ile uçtan uca TLS şifrelemesi eklenebilir.
- **Kullanıcı Yetkilendirme / Parola:** Girişler kullanıcı adı bazlıdır; parola veya veritabanı (SQL) tabanlı kalıcı kullanıcı hesabı sistemi genişletme olarak eklenebilir.
- **Dosya/Resim Transferi:** İlerleyen sürümlerde metin mesajlarına ek olarak dosya ve görsel transferi desteği entegre edilebilir.

---

## 📋 Teslim Kontrol Listesi

- [x] GitHub profil bağlantısı Classroom'a eklenecek şekilde hazırlandı.
- [x] Repository adı föyde önerildiği şekilde `YMH219-ChatApp` olarak adlandırıldı.
- [x] Kaynak kodlar eksiksiz ve bağımsız derlenebilir durumdadır.
- [x] `.gitignore` dosyası eklendi; `bin/`, `obj/`, `.vs/` gibi gereksiz klasörler hariç tutuldu.
- [x] `README.md` dosyası tüm zorunlu başlıkları ve ekran görüntüsü referanslarını içeriyor.
- [x] Kademeli, detaylı ve anlamlı commit geçmişi oluşturuldu.
- [x] Teslim tarihi (30 Kasım 2026, 23:59) öncesinde tamamlandı.
