# KnitFlow – Üretim Takip Sistemi (Backend API)

> **Durum:** Aktif geliştirme aşamasında (Work in Progress)

Triko üretim atölyesi için sipariş oluşturma, renk/beden/parti dağılımı, çuval kapasitesine göre otomatik çuval ve parça planlama, rol tabanlı kullanıcı yönetimi ve merkezi loglama süreçlerini yöneten **ASP.NET Core Web API** projesi.

---

## Teknoloji Yığını

- **.NET 10** / **ASP.NET Core Web API**
- **PostgreSQL** (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- **Entity Framework Core 10** ve **Dapper** (yazma ve ilişkisel işlemler EF Core ile, filtreli ve sayfalı log sorguları Dapper ile)
- **JWT Bearer Authentication** ve rol tabanlı yetkilendirme (`Admin`, `Operatör`)
- **BCrypt.Net-Next** (şifre hash'leme)
- **AutoMapper** (DTO dönüşümleri)
- **Swashbuckle.AspNetCore** (JWT destekli Swagger / OpenAPI dokümantasyonu)
- **DotNetEnv** (ortam değişkenleri yönetimi)

---

## Tamamlanan Özellikler

- **Kimlik Doğrulama & Brute-Force Koruması (`AuthServices`):**
  - BCrypt ile parola doğrulama ve `RememberMe` seçeneğine göre 12 saat veya 7 gün geçerli JWT token üretimi.
  - `LoginAttempts` takibi ile aynı IP adresinden 3 hatalı giriş denemesinde 24 saatlik otomatik engelleme.
  - Engelli IP'leri listeleme ve engel kaldırma endpoint'leri.
- **Kullanıcı Yönetimi (`UserService`):**
  - Arama, rol ve aktiflik durumuna göre filtreli kullanıcı listeleme, oluşturma, güncelleme, aktif/pasif durumu değiştirme ve silme.
- **Sipariş & Otomatik Çuval Planlama (`OrderService`):**
  - Yalnızca `Admin` rolünün erişebildiği sipariş oluşturma akışı (`[Authorize(Roles = "Admin")]`).
  - Siparişin ürün bileşenleri (`ProductComponents`) ve renk/beden/parti dağılımlarına (`Distributions`) göre `BagCapacity` bazında `Bags` ve `BagComponents` kayıtlarını otomatik oluşturur.
- **Merkezi Loglama (`LogServices`):**
  - Sistem olaylarını kaydeder; Dapper ile arama, tarih aralığı, log tipi filtreleme ve sayfalama (`PagedResultDto`) destekler.

---

## Veri Modeli (9 Entity)

- `User`
- `Order`
- `ProductComponent`
- `Distribution`
- `Bag`
- `BagComponent`
- `Log`
- `LoginAttempt`
- `MlPrediction`

---

## Mevcut API Endpoint'leri

| Metot | Endpoint | Açıklama | Yetki |
|---|---|---|---|
| `POST` | `/api/Auth/login` | Giriş ve JWT token üretimi | Herkese açık |
| `GET` | `/api/Auth/me` | Oturum açan kullanıcı bilgisi | `[Authorize]` |
| `GET` | `/api/Auth/banned-ips` | Engelli IP listesi | — |
| `POST` | `/api/Auth/unban/{id}` | IP engelini kaldırma | — |
| `GET` | `/api/Users` | Filtreli kullanıcı listesi (`search`, `role`, `isActive`) | — |
| `GET` | `/api/Users/{id}` | Kullanıcı detayı | — |
| `POST` | `/api/Users` | Yeni kullanıcı oluşturma | — |
| `PUT` | `/api/Users` | Kullanıcı güncelleme | — |
| `PATCH` | `/api/Users/{id}/toggle-status` | Aktif/pasif durumu değiştirme | — |
| `DELETE` | `/api/Users/{id}` | Kullanıcı silme | — |
| `POST` | `/api/Orders` | Sipariş ve otomatik çuval/parça planı oluşturma | `Admin` |
| `GET` | `/api/Logs` | Filtreli ve sayfalı log listesi (`search`, `startDate`, `endDate`, `logType`, `Page`, `PageSize`) | — |

---

## Devam Eden / Planlanan Modüller

- Sipariş listeleme ve detay endpoint'leri
- Operatör üretim (parça başlat/bitir) akışı
- Verimlilik raporları
- Frontend entegrasyonu

---

## Kurulum ve Çalıştırma

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- PostgreSQL

### Ortam Değişkenleri

`KnitFlow_Api` klasörü altında `.env` dosyası oluşturun:

```env
CONNECTION_STRING=Host=localhost;Port=5432;Database=knitflow_db;Username=postgres;Password=your_password
JWT_KEY=your_super_secret_jwt_signing_key_min_32_chars
JWT_ISSUER=KnitFlowApi
JWT_AUDIENCE=KnitFlowClient
```

### Çalıştırma

```bash
dotnet run --project KnitFlow_Api
```

Geliştirme ortamında Swagger arayüzüne `/swagger` adresinden erişebilirsiniz.
