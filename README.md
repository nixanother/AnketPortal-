# Anket Portalı

İnternet Programcılığı I dersi proje ödevi: **Anket Hazırlama Portalı**.
ASP.NET Core MVC ile hazırlanmış; yöneticinin anket oluşturduğu, üyelerin anketlere katılıp sonuçları yüzdelerle görebildiği bir web uygulaması.

**Öğrenci:** Zeynep Hüma Esen

**Tanıtım videosu:** _(YouTube linki buraya eklenecek)_

## Özellikler

### Genel arayüz (kullanıcılar)
- Ana sayfa: portal tanıtımı, aktif anket / cevap / üye sayıları, son eklenen anketler
- Aktif anketleri listeleme, ankete katılma (her anket bir kez cevaplanabilir)
- Sonuçlar: her şıkkın kaç kişi tarafından seçildiği ve yüzdesi
- Üyelik: kayıt olma (profil fotoğrafıyla), giriş, çıkış
- Profilim: bilgileri ve fotoğrafı güncelleme, şifre değiştirme, katıldığım anketler

### Yönetici paneli (`/Admin`, sadece Admin rolü)
- Genel bakış: anket, soru, cevap ve üye sayıları
- **SignalR** ile canlı bildirim: yeni cevap, yeni üye ve anket değişiklikleri sayfa yenilenmeden görünür
- Anket ekleme, düzenleme, silme, aktif/pasif yapma
- Soru ve seçenek ekleme, düzenleme, silme (**AJAX** ile, sayfa yenilenmeden)
- Kullanıcılar: tüm üyeler ve rollerinin değiştirilmesi (AJAX)
- Roller: rol ekleme ve silme (AJAX)

## Kullanılan teknolojiler
- ASP.NET Core MVC (.NET 10), tek katmanlı yapı
- Entity Framework Core, **Code-First** ve Migration
- SQL Server (LocalDB)
- **Repository** deseni: `GenericRepository<T>` ve her tablo için ayrı repository
- Model ve ViewModel ayrımı, **AutoMapper** ile dönüşüm
- **ASP.NET Identity** üyelik sistemi, cookie tabanlı oturum, rol tabanlı yetkilendirme
- **SignalR** (yönetici panelinde canlı bildirim)
- jQuery AJAX
- Bootstrap 5 (genel arayüz), SB Admin 2 / Bootstrap 4 (yönetici paneli)

## Veritabanı
| Tablo | Açıklama |
|---|---|
| Surveys | Anketler (başlık, açıklama, aktif/pasif) |
| Questions | Sorular (SurveyId ile ankete bağlı) |
| Options | Seçenekler (QuestionId ile soruya bağlı) |
| Answers | Kim hangi seçeneği işaretledi (OptionId, UserId) |
| AspNetUsers, AspNetRoles, AspNetUserRoles | ASP.NET Identity kullanıcı ve rol tabloları |

Tüm tablolar `BaseEntity` (Id, IsActive, Created, Updated) sınıfından türer; Created ve Updated alanları `AppDbContext` içinde otomatik doldurulur.

## Klasör yapısı
```
AnketPortalı/
├── Areas/Admin/      Yönetici paneli (controller ve view'lar)
├── Controllers/      Genel arayüz: Home, Survey, Account, Profile
├── Helpers/          Identity için Türkçe hata mesajları, claim üretici
├── Hubs/             SignalR hub (AnketHub)
├── Mapping/          AutoMapper eşleştirmeleri (MapProfile)
├── Migrations/       EF Core migration dosyaları
├── Models/           Veritabanı tabloları ve AppDbContext
├── Repositories/     GenericRepository ve tablo repository'leri
├── ViewModels/       Formlar ve sayfalar için modeller
└── Views/            Genel arayüz sayfaları
```

## Çalıştırma
1. Projeyi Visual Studio ile açın.
2. Gerekirse `appsettings.json` içindeki bağlantı cümlesini (`DefaultConnection`) düzenleyin.
3. Package Manager Console'da `Update-Database` çalıştırın (uygulama açılışta bekleyen migration'ları da kendisi uygular).
4. Projeyi çalıştırın (F5).

Uygulama ilk açılışta **Admin** ve **Uye** rollerini ve bir yönetici hesabı oluşturur:

| Kullanıcı adı | Şifre |
|---|---|
| admin | Admin123! |

Yeni kayıt olan kullanıcılar **Uye** rolünde başlar; yönetici panelindeki Kullanıcılar sayfasından rolleri değiştirilebilir.
