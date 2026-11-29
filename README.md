<div align="center">

# 📮 Ulak

[English documentation](README.en.md) · [Katkıda bulunma](CONTRIBUTING.md) · [Güvenlik politikası](SECURITY.md)

### ASP.NET Core MVC ile geliştirilmiş, güvenli ve tam donanımlı **kurum içi mesajlaşma (mail)** web uygulaması

[![MyAcademy](https://img.shields.io/badge/MyAcademy-2.%20Proje-D85A30?style=for-the-badge)]()
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core%20MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0.10-6DB33F?style=for-the-badge)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE.txt)

[Özellikler](#-özellikler) • [Ekran Görüntüleri](#-proje-ekran-görüntüleri) • [Teknoloji Yığını](#️-teknoloji-yığını) • [Mimari](#-mimari--proje-yapısı) • [Kurulum](#-kurulum) • [Veritabanı Şeması](#️-veritabanı-şeması)

</div>

---

## 📖 Proje Hakkında

**Ulak**, kurum içi yazışmalar için geliştirilmiş, **ASP.NET Core MVC (.NET 10)** tabanlı güvenli bir web mesajlaşma uygulamasıdır. Kayıtlı her kullanıcı diğer kayıtlı kullanıcılara mesaj gönderebilir, mesajlarını kategorilere ayırabilir, dosya ekleyebilir ve mesaj kutusunu (gelen/gönderilen/önemli/taslak/çöp) tam bir e-posta istemcisi gibi yönetebilir.

Proje iki ana katmandan oluşur:

- 📥 **Kullanıcı Alanı:** Giriş yapmış her kullanıcının erişebildiği; gelen kutusu, gönderilenler, önemli mesajlar, taslaklar, çöp kutusu, kategori yönetimi, profil ve engellenen kullanıcılar bölümleri.
- 🔐 **Yönetim Paneli (Admin):** `Admin` rolündeki kullanıcıların erişebildiği; site geneli istatistikler, kullanıcı/rol yönetimi ve şikayet edilen mesajların incelendiği kontrol merkezi.

Veri tabanı tarafı tamamen **Entity Framework Core (Code-First)** ile yönetilir; örnek (seed) kullanıcılar, kategoriler ve mesajlar da elle girilmiş sabit veri değil, uygulama ilk açıldığında **programatik olarak üretilen** dinamik verilerdir.

---

## ✨ Özellikler

### 🔑 Kimlik Doğrulama ve Profil
- Kayıt olma, giriş yapma, şifremi unuttum / e-posta bağlantısıyla şifre sıfırlama
- Art arda 5 başarısız girişte **hesap kilitleme** (15 dakika)
- Güçlü şifre politikası (en az 8 karakter, büyük + küçük harf + rakam)
- Profil düzenleme (ad, soyad, profil fotoğrafı — tür/boyut/gerçek görsel doğrulaması ile)

### 📬 Mesajlaşma
- Gelen kutusu, gönderilenler, önemli mesajlar, taslaklar, çöp kutusu
- **Zengin metin editörü** (Quill.js) ile mesaj yazımı, sunucu tarafında HTML temizleme (sanitization)
- **Dosya eki** gönderme (mesaj başına en fazla 5 dosya, dosya başı 10MB), yalnızca mesajın tarafları indirebilir
- Yanıtlama, gelişmiş arama/filtreleme (konu, gönderen, tarih aralığı, kategori, okunma/önem durumu)
- **Toplu işlem**: birden fazla mesajı tek seferde okundu/okunmadı/yıldızlı yapma veya çöpe taşıma
- Okundu / yıldızlı / çöp durumları **taraf bazlıdır** — bir mesajı silmen karşı tarafın kopyasını etkilemez; kalıcı silme yalnızca iki taraf da sildiğinde gerçekleşir
- Kategorilere göre mesaj etiketleme ve filtreleme
- **Kullanıcı engelleme** — engellenen kullanıcıyla karşılıklı mesaj gönderimi reddedilir
- Mesaj şikayet etme (yönetici inceleme kuyruğuna düşer)

### 🛡️ Yönetim Paneli
- Toplam/aktif kullanıcı, toplam/bugünkü mesaj, okunmamış/çöpteki mesaj istatistikleri
- En çok mesaj gönderen kullanıcılar ve en çok kullanılan kategoriler listesi
- Kullanıcı listeleme, aktif/pasif yapma, rol atama
- Şikayet edilen mesajları inceleme ve kalıcı olarak kaldırma

### 🎨 Arayüz
- **Karanlık / aydınlık mod** (sağ üstteki düğmeyle değiştirilir, tercih tarayıcıda saklanır)
- Duyarlı (responsive), Bootstrap 5.3 tabanlı, marka renkli özel tema

---

## 📸 Proje Ekran Görüntüleri

### 🔑 Kimlik Doğrulama
<p align="center"><img src="screenshots/1_Login.jpg" width="100%"></p>
<p align="center"><img src="screenshots/2_LoginUnuttum.jpg" width="100%"></p>
<p align="center"><img src="screenshots/3_LoginKayıt.jpg" width="100%"></p>

### 📬 Mesajlaşma
<p align="center"><img src="screenshots/4_GelenKutusu.jpg" width="100%"></p>
<p align="center"><img src="screenshots/4_GelenKutusuDetay.jpg" width="100%"></p>
<p align="center"><img src="screenshots/5_Gönderilenler.jpg" width="100%"></p>
<p align="center"><img src="screenshots/5_GönderilenlerDetay.jpg" width="100%"></p>
<p align="center"><img src="screenshots/6_ÖnemliMesajlar.jpg" width="100%"></p>
<p align="center"><img src="screenshots/7_Taslaklar.jpg" width="100%"></p>
<p align="center"><img src="screenshots/8_ÇöpKutusu.jpg" width="100%"></p>
<p align="center"><img src="screenshots/9_Kategorilerim.jpg" width="100%"></p>
<p align="center"><img src="screenshots/10_KategoriEkle.jpg" width="100%"></p>

### 🛡️ Yönetim Paneli
<p align="center"><img src="screenshots/11_İstasitikPaneli.jpg" width="100%"></p>
<p align="center"><img src="screenshots/12_KullanıcıYönetimi.jpg" width="100%"></p>
<p align="center"><img src="screenshots/13_ŞikayetHavuzu.jpg" width="100%"></p>

### 🎨 Karanlık Mod
<p align="center"><img src="screenshots/14_KaranlıkMod.jpg" width="100%"></p>

---

## 🛠️ Teknoloji Yığını

| Katman | Teknoloji |
|---|---|
| **Framework** | ASP.NET Core MVC (.NET 10.0) |
| **Dil** | C# |
| **ORM** | Entity Framework Core 10.0.10 (Code-First + Migrations) |
| **Veritabanı** | Microsoft SQL Server (SQL Server Express) |
| **Kimlik Doğrulama** | ASP.NET Core Identity (Cookie tabanlı) |
| **Frontend** | Razor Views (`.cshtml`), Bootstrap 5.3, Bootstrap Icons, jQuery |
| **Zengin Metin Editörü** | Quill.js |
| **HTML Temizleme** | HtmlSanitizer |
| **Görsel Doğrulama** | SixLabors.ImageSharp |
| **Mimari Desen** | MVC (Model – View – Controller) + ViewComponent'ler |
| **Lisans** | MIT |

---

## 🏗️ Mimari & Proje Yapısı

Proje, sorumlulukların net biçimde ayrıldığı katmanlı bir MVC yapısı kullanır:

```
IdentityMail.Web/
├── Controllers/               # İş mantığı ve HTTP uç noktaları
│   ├── AuthController.cs            # Giriş, kayıt, şifre sıfırlama
│   ├── MessageController.cs         # Mesaj kutuları, gönderme, toplu işlem, ekler
│   ├── CategoryController.cs        # Kategori CRUD
│   ├── BlockController.cs           # Kullanıcı engelleme
│   ├── ProfileController.cs         # Profil düzenleme, şifre değiştirme
│   ├── AdminController.cs           # İstatistikler, kullanıcı/rol yönetimi, şikayetler
│   └── HomeController.cs            # Kök yönlendirme
│
├── Context/
│   ├── AppDbContext.cs              # EF Core DbContext + tüm DbSet'ler
│   └── AppDbContextFactory.cs       # Tasarım zamanı (dotnet ef) context fabrikası
│
├── Entities/                  # Veritabanı varlık (entity) sınıfları
│   ├── AppUser.cs, AppRole.cs
│   ├── UserMessage.cs, MessageAttachment.cs, MessageReport.cs
│   ├── Category.cs, BlockedUser.cs
│
├── Models/ViewModels/         # Sayfa bazlı ViewModel sınıfları
│   ├── AuthViewModels.cs, ProfileViewModels.cs
│   ├── MessageViewModels.cs, AdminViewModels.cs
│
├── DTOs/                      # Kategori formu için veri transfer nesnesi
│   └── CategoryDtos/
│
├── Helpers/                   # Paylaşılan yardımcı sınıflar
│   ├── FileUploadValidator.cs       # Dosya/görsel uzantı, tür, boyut doğrulama
│   └── HtmlContentUtils.cs          # Mesaj gövdesi sanitizasyonu ve etiket temizleme
│
├── services/                  # Servis katmanı
│   ├── IEmailService.cs, SmtpEmailService.cs
│
├── CustomValidation/
│   └── CustomErrorDescriber.cs      # Türkçe Identity hata mesajları
│
├── ViewComponents/
│   └── SidebarViewComponent.cs      # Kenar menü (kategoriler, okunmamış sayacı)
│
├── Views/                     # Razor görünümleri
│   ├── Auth/, Message/, Category/, Block/, Profile/, Admin/, Shared/
│
├── Extensions/
│   └── DataSeeder.cs                # Programatik örnek veri üretimi (kullanıcı/mesaj/kategori)
│
├── Migrations/                 # EF Core veritabanı migration geçmişi
├── App_Data/message-attachments/  # Mesaj ekleri (wwwroot dışında, korumalı)
├── wwwroot/                    # Statik dosyalar (css, js, lib, görseller)
├── Program.cs                  # Uygulama başlangıç/middleware yapılandırması
└── appsettings.json
```

### 🔄 Mimari Notlar
- **Taraf bazlı mesaj durumu:** `UserMessage` üzerinde okundu/önemli/çöp bilgisi gönderen ve alıcı için ayrı sütunlarda tutulur (`IsReadBySender/IsReadByReceiver` vb.), böylece bir tarafın işlemi diğerini etkilemez.
- **Yetkilendirme:** Kullanıcı controller'ları `[Authorize]`, admin controller'ı `[Authorize(Roles = "Admin")]` ile korunur; `Auth` alanı herkese açıktır.
- **Güvenlik katmanı:** Global CSRF (antiforgery) filtresi, mesaj gövdesi için sunucu taraflı HTML sanitizasyonu, dosya yükleme doğrulaması ve mesaj eklerinin `wwwroot` dışında, yalnızca sahiplerince indirilebilir şekilde saklanması.

---

## 🗄️ Veritabanı Şeması

Uygulama, **Code-First** yaklaşımıyla EF Core Migrations üzerinden yönetilen aşağıdaki varlıklara sahiptir:

| Varlık | Açıklama |
|---|---|
| `AppUser` | Kullanıcı hesabı (ASP.NET Identity tabanlı, ad-soyad, profil görseli, aktif/pasif durumu ile genişletilmiş) |
| `AppRole` | Roller (`Admin`, `User`) |
| `UserMessage` | Mesajlar — gönderen, alıcı, konu, gövde, kategori ve taraf bazlı okundu/önemli/çöp durumları |
| `MessageAttachment` | Mesaj ekleri (dosya adı, saklanan ad, tür, boyut) |
| `MessageReport` | Şikayet edilen mesajlar |
| `Category` | Kullanıcıya özel mesaj kategorileri |
| `BlockedUser` | Engellenen kullanıcı ilişkileri |

> 🔗 İlişkiler, EF Core Fluent API üzerinden `Migrations/` klasöründeki geçmişle senkronize biçimde yönetilmektedir.

---

## 🚀 Kurulum

### Ön Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server / SQL Server Express (LocalDB da uygundur)
- Visual Studio 2022+ / Visual Studio Code

### Adımlar

**1. Projeyi açın**
```bash
cd IdentityMail.Web
```

**2. Veritabanı bağlantısını yapılandırın**

`appsettings.json` içindeki bağlantı dizesini kendi SQL Server ortamınıza göre güncelleyin:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=IdentityMailDb;Integrated Security=True;TrustServerCertificate=True;"
}
```

**3. (Opsiyonel) E-posta ayarları**

Gerçek e-posta gönderimi için `EmailSettings` bölümünü kendi SMTP bilgilerinizle doldurun. Doldurmasanız da sorun değil — **Development** ortamında gönderilecek her e-postanın içeriği (doğrulama bağlantısı, şifre sıfırlama linki vb.) konsola da yazdırılır, böylece gerçek SMTP olmadan test edebilirsiniz.

**4. Uygulamayı çalıştırın**
```bash
dotnet run
```
Uygulama ilk açılışta veritabanını otomatik oluşturur, migration'ları uygular ve örnek (seed) verilerle doldurur — elle ekstra bir kurulum adımı gerekmez.

**5. Tarayıcıda açın**
```
https://localhost:7116
```

### 🔑 Test Hesapları

Seed işlemi sonrası aşağıdaki hesaplar hazır gelir:

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | `admin@ulak.com` | `Admin123!` |
| Kullanıcı (örnek) | `ali.celik4@ulak.com` | `Test123!` |

Diğer seed kullanıcılarının e-postaları `ad.soyadN@ulak.com` formatındadır. Seed verisi (kullanıcılar, kategoriler, mesajlar) tamamen programatik olarak üretilir, elle girilmiş sabit veri içermez.

---

## 🔒 Güvenlik Notu

Bu proje bir **eğitim projesi** olarak geliştirilmiştir; yine de aşağıdaki güvenlik önlemleri baştan itibaren uygulanmıştır:

- Tüm formlarda **CSRF koruması** aktiftir (global antiforgery filtresi)
- Mesaj gövdesi kaydedilmeden önce **HTML sanitize edilir** (XSS koruması)
- Profil fotoğrafı ve mesaj ekleri; uzantı, MIME türü ve boyut kontrolünden geçer, profil görselleri ayrıca gerçek bir görsel olup olmadığı için decode edilir
- Mesaj ekleri `wwwroot` dışında saklanır ve yalnızca mesajın tarafları (gönderen/alıcı) indirebilir
- Şifreler ASP.NET Identity'nin standart PBKDF2 tabanlı **tek yönlü hash'i** ile saklanır — geri döndürülemez
- Art arda başarısız giriş denemelerinde **hesap kilitleme** devrededir

Üretim (production) ortamına taşımadan önce gerçek SMTP kimlik bilgilerinin `appsettings.json` yerine ortam değişkenleri / Secret Manager üzerinden yönetilmesi önerilir.

---

## 📄 Lisans

Bu proje **MIT Lisansı** ile lisanslanmıştır. Detaylar için [LICENSE.txt](LICENSE.txt) dosyasına bakınız.

---

<div align="center">

Geliştirilme amacı: **MyAcademy eğitim programı — 2. Proje**

⭐ Projeyi beğendiyseniz bir yıldız bırakmayı unutmayın!

</div>
