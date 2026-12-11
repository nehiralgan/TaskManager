# Görev Yöneticisi (Task Manager) API

Kullanıcıların günlük, haftalık ve aylık periyotlarda görevlerini planlayabildiği, takip edebildiği ve tamamlanma oranlarını raporlayabildiği **.NET 8** tabanlı RESTful Web API projesidir.

---

## Kullanılan Teknolojiler ve Kütüphaneler

* **Framework:** .NET 8 (ASP.NET Core Web API)
* **Veritabanı & ORM:** PostgreSQL 16, Entity Framework Core (Npgsql)
* **Kimlik Doğrulama & Güvenlik:** JWT (Access & Refresh Token), BCrypt.Net
* **Validasyon & Hata Yönetimi:** FluentValidation, Result Pattern, Global Exception Middleware
* **Dokümantasyon & İzleme:** Swagger / OpenAPI, Serilog (Structured Logging), Health Checks
* **Test & Konteynerizasyon:** xUnit, Moq, Docker & Docker Compose

---

## Proje Mimarisi ve Katmanların Sorumlulukları

Proje, bağımlılıkların dıştan içe doğru aktığı **Clean Architecture** prensiplerine uygun olarak 4 ana katmandan ve 1 birim test projesinden oluşmaktadır:

1. **`TaskManager.Domain` (Çekirdek Katman)**
   * Veritabanı varlıklarını (`User`, `TaskItem`), enum tanımlarını (`TaskItemStatus`, `TaskPeriod`), ortak temel sınıfları (`BaseEntity`) ve repository arayüzlerini (`IUserRepository`, `ITaskRepository`) barındırır.
   * Hiçbir dış kütüphaneye veya katmana bağımlılığı yoktur.

2. **`TaskManager.Application` (Uygulama / İş Mantığı Katmanı)**
   * İş kurallarını (`AuthService`, `TaskService`), veri taşıma nesnelerini (`DTOs`), mapping extension metotlarını, girdi doğrulama kurallarını (`FluentValidation`), `Result` yapısını ve sabitleri (`Constants`) içerir.
   * Veritabanı erişimini doğrudan `DbContext` yerine yalnızca `Domain` katmanındaki arayüzler üzerinden gerçekleştirir.

3. **`TaskManager.Infrastructure` (Altyapı ve Veri Erişim Katmanı)**
   * PostgreSQL veritabanı bağlantısını (`AppDbContext`), Fluent API konfigürasyonlarını (`IEntityTypeConfiguration`), EF Core migration dosyalarını, repository implementasyonlarını, şifre hash'leme (`BCrypt`) ve JWT token üretim servislerini barındırır.

4. **`TaskManager.API` (Sunum Katmanı)**
   * Dış dünyaya açılan REST uç noktalarını (`AuthController`, `TasksController`), merkezi hata yakalama ara katmanını (`GlobalExceptionMiddleware`), Swagger yapılandırmasını, Serilog loglamasını ve `/health` sağlık kontrolü uç noktasını içerir.
   * Controller sınıfları iş mantığı barındırmaz; yalnızca isteği ilgili servise iletip standart yanıt döner.

5. **`TaskManager.UnitTests` (Birim Test Katmanı)**
   * `xUnit` ve `Moq` kullanılarak domain varsayılanlarını, validasyon kurallarını, `Result` yapısını ve `TaskService` iş mantığını doğrulayan birim testlerini içerir.

---

## Alınan Mimari Kararlar ve Gerekçeleri

* **Clean Architecture & DTO İzolasyonu:** İş mantığını HTTP katmanından ve veritabanı detaylarından ayırmak, veritabanı tablolarını (`Entity`) doğrudan dışarı açmamak ve test edilebilirliği artırmak için katmanlı yapı ve DTO ayrımı tercih edildi.
* **Result Pattern & Global Exception Middleware:** Beklenen iş kuralları hatalarını (`404 Not Found`, `403 Forbidden`, `409 Conflict` vb.) `try-catch` blokları yerine okunabilir bir `Result<T>` nesnesiyle yönetmek; beklenmeyen sistem hatalarını ise tek bir merkezi middleware üzerinden standart formatta yakalamak için bu yapı kurgulandı.
* **PostgreSQL İsimlendirme Standartları & Soft Delete:** Veritabanı şemasında PostgreSQL standartlarına uyum sağlamak amacıyla `snake_case` tablo/kolon isimleri ve Fluent API yapılandırmaları kullanıldı. Veri kaybını önlemek için fiziksel silme yerine `IsDeleted` alanı ile Soft Delete uygulandı.
* **Salt Okunur Sorgularda `AsNoTracking`:** Listeleme ve filtreleme sorgularında Entity Framework Core change-tracker yükünü azaltmak için `AsNoTracking()` tercih edildi.

---

## Kurulum ve Çalıştırma

### 1. Docker Compose ile Çalıştırma (Önerilen)

Bilgisayarınızda **Docker Desktop** kurulu ve çalışır durumdaysa, proje ana dizininde tek komutla hem PostgreSQL veritabanını hem de API uygulamasını ayağa kaldırabilirsiniz:

    ```
    docker compose up -d --build
    ```

Uygulama ayağa kalktığında (veritabanı migration işlemleri otomatik uygulanır):
* **Swagger UI:** `http://localhost:8080/swagger`
* **Health Check:** `http://localhost:8080/health`

Sistemi durdurmak için:

    ```
    docker compose down
    ```

### 2. Birim Testlerini Çalıştırma

    ```
    dotnet test
    ```

---

## Temel API Uç Noktaları

| Metot | Uç Nokta | Açıklama | Yetki |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Auth/register` | Yeni kullanıcı kaydı oluşturur ve token döner | Herkese Açık |
| `POST` | `/api/Auth/login` | Kullanıcı girişi yapar ve JWT token üretir | Herkese Açık |
| `POST` | `/api/Auth/refresh-token` | Süresi dolan access token'ı yeniler | Herkese Açık |
| `POST` | `/api/Tasks` | Yeni görev oluşturur | JWT Gerekli |
| `GET` | `/api/Tasks` | Kullanıcının görevlerini sayfalı ve filtreli listeler | JWT Gerekli |
| `GET` | `/api/Tasks/{id}` | Tek bir görevin detayını getirir | JWT Gerekli |
| `PUT` | `/api/Tasks/{id}` | Mevcut görevi günceller | JWT Gerekli |
| `DELETE` | `/api/Tasks/{id}` | Görevi siler (Soft Delete) | JWT Gerekli |
| `GET` | `/api/Tasks/report` | Seçilen periyoda göre tamamlanma istatistiklerini döner | JWT Gerekli |