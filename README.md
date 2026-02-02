🔐 CyroAuth Persistent Identity API
CyroAuth, CyroTech ekosistemi için geliştirilmiş, yüksek güvenlikli ve kalıcı veri depolama özellikli bir Kimlik Doğrulama (Authentication) API çözümüdür. Bu demo, kullanıcı kayıt, giriş ve oturum yönetimi süreçlerini modern backend mimarileriyle simüle eder.

Güvenlik Notu: "Gelecek, güvenli ellerde inşa edilir." CyroAuth, kullanıcı verilerini korumayı ve yetkilendirme süreçlerini standartlara uygun hale getirmeyi amaçlayan bir prototiptir.

🛠 Teknik Yetkinlikler & Mimari
Persistent Data Management (Kalıcı Hafıza): Kullanıcı verilerinin sistem kapansa dahi korunmasını sağlayan veri depolama mantığı (Entity Framework Core entegrasyonu hazırlığı ile).

Identity Management: Kullanıcı kayıt (Sign-up) ve giriş (Login) akışlarının yönetimi.

Security Standards: Parola güvenliği ve veri bütünlüğü odaklı backend kurgusu.

Service-Oriented Architecture (SOA): Kimlik doğrulama süreçlerinin diğer sistemlerden bağımsız bir servis olarak çalışabileceği modüler yapı.

🧬 Teknoloji Stack
Backend: .NET 10.0 Web API

Language: C# 

Data Access: Repository Pattern mantığı ile veri soyutlama.

Documentation: Swagger UI entegrasyonu.

📂 Proje Yapısı
Plaintext
├── CyroAuthAPI/
│   ├── Controllers/    # Auth endpoint'leri (Login, Register vb.)
│   ├── Data/           # Veritabanı bağlamı ve kalıcı depolama ayarları
│   ├── Services/       # Kimlik doğrulama ve iş mantığı katmanı
│   ├── Models/         # User ve Auth DTO (Data Transfer Object) sınıfları
│   └── Program.cs      # Middleware ve servis konfigürasyonları
└── README.md
🎯 Geliştirme Planı
Bu demonun bir sonraki aşamasında eklenecek özellikler:

[ ] JWT (JSON Web Token): Token tabanlı güvenli oturum yönetimi.

[ ] Refresh Token: Kesintisiz kullanıcı deneyimi için yenileme anahtarları.

[ ] Role-Based Authorization (RBAC): Kullanıcı rollerine göre (Admin, User) yetkilendirme.

[ ] Password Hashing: SHA256 veya BCrypt ile parola şifreleme katmanı.

🚀 Çalıştırma Talimatları
Projeyi klonlayın.

dotnet restore ile bağımlılıkları yükleyin.

dotnet run ile API'yi başlatın.

Swagger üzerinden kullanıcı kayıt ve giriş senaryolarını test edin.
