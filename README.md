# 🚀 Portfolio MVC

Modern, responsive ve tamamen yönetilebilir kişisel portfolio web sitesi. ASP.NET Core MVC, Entity Framework Core ve SQL Server ile geliştirilmiştir.

![Hero Section](wwwroot/screenshots/hero.png)

## ✨ Özellikler

### 🌐 Frontend
- **Modern UI/UX** - Tailwind CSS ile tasarlanmış şık ve profesyonel arayüz
- **Responsive Tasarım** - Tüm cihazlarda mükemmel görüntüleme
- **Dark Theme** - Göz yormayan karanlık tema
- **Smooth Animations** - Akıcı geçişler ve animasyonlar
- **Single Page Experience** - Tek sayfa deneyimi ile hızlı navigasyon

### 📊 Portfolio Bölümleri
- **Hero Section** - Profil fotoğrafı, ad, unvan ve sosyal medya linkleri
- **Yetenekler** - Yüzdelik seviye göstergeli teknik beceriler
- **Eğitim** - Akademik geçmiş timeline görünümü
- **Deneyim** - İş tecrübeleri ve pozisyonlar
- **Projeler** - Kategorilenmiş proje portföyü
- **Sertifikalar & Ödüller** - Başarılar ve sertifikalar
- **İletişim Formu** - Ziyaretçi mesaj gönderimi

### 🔐 Admin Panel
- **Dashboard** - Genel istatistikler ve son mesajlar
- **Tam CRUD İşlemleri** - Tüm içerikler için oluştur, oku, güncelle, sil
- **Profil Yönetimi** - Fotoğraf yükleme dahil kişisel bilgi güncelleme
- **Dosya Yükleme** - Profil fotoğrafı ve proje görselleri yükleme
- **Mesaj Yönetimi** - Gelen mesajları görüntüleme ve yönetme

![Admin Dashboard](wwwroot/screenshots/admin-dashboard.png)

## 🛠️ Teknolojiler

| Kategori | Teknoloji |
|----------|-----------|
| **Backend** | ASP.NET Core 8.0 MVC |
| **ORM** | Entity Framework Core |
| **Veritabanı** | SQL Server |
| **Frontend** | Tailwind CSS, JavaScript |
| **İkonlar** | Google Material Symbols |

## 📁 Proje Yapısı

```
PortfolioMVC/
├── Areas/
│   └── Admin/
│       ├── Controllers/     # Admin controller'ları
│       └── Views/           # Admin view'ları
├── Controllers/
│   └── HomeController.cs    # Ana site controller
├── Models/                  # Entity modelleri
├── Views/
│   ├── Home/               # Ana sayfa view'ları
│   └── Shared/
│       └── Components/     # Yeniden kullanılabilir bileşenler
├── ViewComponents/         # View Component sınıfları
└── wwwroot/
    ├── css/               # Stil dosyaları
    ├── js/                # JavaScript dosyaları
    └── uploads/           # Yüklenen dosyalar
```

## 🚀 Kurulum

### Gereksinimler
- .NET 8.0 SDK
- SQL Server (LocalDB veya Express)
- Visual Studio 2022 / VS Code

### Adımlar

1. **Repository'yi klonlayın**
   ```bash
   git clone https://github.com/kullaniciadi/PortfolioMVC.git
   cd PortfolioMVC
   ```

2. **Veritabanı bağlantı string'ini güncelleyin**
   
   `appsettings.json` dosyasında connection string'i düzenleyin:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDB;Trusted_Connection=True;"
     }
   }
   ```

3. **Veritabanını oluşturun**
   ```bash
   dotnet ef database update
   ```

4. **Uygulamayı çalıştırın**
   ```bash
   cd PortfolioMVC
   dotnet run
   ```

5. **Tarayıcıda açın**
   - Ana Site: `https://localhost:5001`
   - Admin Panel: `https://localhost:5001/Admin`

## 📸 Ekran Görüntüleri

### Ana Site
| Hero | Yetenekler | Projeler |
|------|------------|----------|
| ![Hero](wwwroot/screenshots/hero.png) | ![Yetenekler](wwwroot/screenshots/skills.png) | ![Projeler](wwwroot/screenshots/projects.png) |

### Admin Panel
| Dashboard | Yetenekler Yönetimi |
|-----------|---------------------|
| ![Dashboard](wwwroot/screenshots/admin-dashboard.png) | ![Skills](wwwroot/screenshots/admin-skills.png) |

## 📝 Veritabanı Tabloları

- **PersonsTable** - Kişisel bilgiler
- **SkillsTable** - Yetenekler ve seviyeler
- **EducationTable** - Eğitim geçmişi
- **ExperienceTable** - İş deneyimleri
- **ProjectsTable** - Projeler
- **CategoriesTable** - Proje kategorileri
- **CertificatesTable** - Sertifikalar
- **AwardsTable** - Ödüller
- **SocialLinksTable** - Sosyal medya linkleri
- **PhoneNumbersTable** - Telefon numaraları
- **MessagesTable** - İletişim mesajları

## 🎨 Özelleştirme

### Renkleri Değiştirmek
`wwwroot/css/site.css` dosyasında CSS değişkenlerini düzenleyin:

```css
:root {
  --primary: #00b4d8;
  --bg-dark: #0a0f1a;
  --card-dark: #111827;
}
```

### Yeni Bölüm Eklemek
1. `Models/` altında yeni entity oluşturun
2. `PortfolioContext.cs`'e DbSet ekleyin
3. `Areas/Admin/Controllers/` altında controller oluşturun
4. `Views/Shared/Components/` altında view component ekleyin

## 👨‍💻 Geliştirici

**Kerem Ordukaya**
- Full Stack Developer & Computer Scientist
- Dokuz Eylül Üniversitesi - Bilgisayar Bilimleri

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

---

⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!
