# EcommercePlatform

Event-driven mikroservis mimarisiyle geliştirilmiş, **Clean Architecture** prensiplerine uygun bir e-ticaret platformu örneğidir. Sipariş oluşturma, stok yönetimi ve bildirim gönderimi birbirinden bağımsız servisler halinde tasarlanmış; servisler arası iletişim **RabbitMQ + MassTransit** üzerinden asenkron mesajlaşma ile sağlanmıştır.

---

## 📌 İçindekiler

- [Mimari](#-mimari)
- [Bağımlılık Şeması](#-bağımlılık-şeması)
- [Servisler & İş Akışı](#-servisler--iş-akışı)
- [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [Öne Çıkan Özellikler](#-öne-çıkan-özellikler)
- [Dayanıklılık: Delegating Handler, Retry & Pipeline Behaviour](#-dayanıklılık-delegating-handler-retry--pipeline-behaviour)
- [Seed (Örnek) Data](#-seed-örnek-data)
- [Docker ile Ayağa Kaldırma](#-docker-ile-ayağa-kaldırma)
- [Servis URL'leri](#-servis-urlleri)

---

## 🏛 Mimari

Proje **Clean Architecture** (Onion / Katmanlı Mimari) yaklaşımıyla kurgulanmıştır. Her mikroservis kendi içinde 4 katmana ayrılır ve bağımlılıklar **daima içeriye (Domain'e) doğru** akar:

| Katman | Sorumluluk |
|--------|------------|
| **Domain** | Entity'ler, value object'ler, domain kuralları ve repository arayüzleri. Hiçbir dış katmana bağımlı değildir. |
| **Application** | Use-case'ler (CQRS – MediatR Command/Handler), iş mantığı ve orchestration. Sadece Domain'e bağımlıdır. |
| **Infrastructure** | EF Core, PostgreSQL, repository implementasyonları, migration'lar ve seed data. |
| **Api / Consumer** | Dış dünyaya açılan uçlar. `Api` HTTP (REST) uçlarını, `Consumer` ise RabbitMQ mesaj tüketicilerini barındırır. |

Bağımlılık yönü kuralı: **Api/Consumer → Application → Domain ← Infrastructure**

Domain katmanı hiçbir şeye bağımlı değildir; Infrastructure ve Application, Domain'de tanımlı arayüzleri implemente eder (Dependency Inversion).

---

## 🔗 Bağımlılık Şeması

```
						 ┌──────────────────────────┐
						 │      EcommercePlatform     │
						 │        .Contracts          │  (Paylaşılan event sözleşmeleri)
						 └──────────────────────────┘
									 ▲
		┌────────────────────────────┼────────────────────────────┐
		│                            │                            │
┌───────────────┐          ┌───────────────┐          ┌───────────────────┐
│  OrderService │          │  StockService │          │ NotificationService│
└───────────────┘          └───────────────┘          └───────────────────┘

Her servisin iç katman bağımlılığı (örnek: OrderService):

		┌──────────────┐          ┌────────────────────┐
		│     Api      │          │      Consumer      │
		└──────┬───────┘          └─────────┬──────────┘
			   │                            │
			   ▼                            ▼
		┌─────────────────────────────────────────┐
		│              Application                 │
		│        (CQRS / MediatR Handlers)         │
		└───────────────────┬─────────────────────┘
							│
							▼
		┌─────────────────────────────────────────┐
		│                Domain                    │◄────────────┐
		│   (Entities, Interfaces, Domain Rules)   │             │
		└─────────────────────────────────────────┘             │
																 │ implements
		┌─────────────────────────────────────────┐             │
		│             Infrastructure               │─────────────┘
		│   (EF Core, PostgreSQL, Repositories)    │
		└─────────────────────────────────────────┘
```

> Ok yönleri "bağımlıdır" ilişkisini gösterir. Tüm oklar Domain'e doğru akar; Domain hiçbir dış katmana bağımlı değildir.

---

## ⚙️ Servisler & İş Akışı

Platform 3 mikroservisten oluşur. Servisler arası iletişim `EcommercePlatform.Contracts` içindeki event sözleşmeleri üzerinden **asenkron** yürütülür.

| Servis | Sorumluluk |
|--------|------------|
| **OrderService** | Sipariş oluşturma ve sipariş durumu yönetimi. |
| **StockService** | Ürün stok takibi, rezervasyon ve stok düşürme. |
| **NotificationService** | Müşteriye bildirim gönderimi. |

**Sipariş oluşturma akışı (event-driven):**

```
1. Client ──POST /api/order/create──► OrderService.Api
2. OrderService ──StockDecreaseRequestedEvent──► RabbitMQ ──► StockService.Consumer
3. StockService stok düşürür ──StockDecreaseItemResultEvent──► RabbitMQ ──► OrderService.Consumer
4. OrderService sipariş durumunu günceller ──OrderStatusUpdatedEvent / SendNotificationEvent──►
5. NotificationService.Consumer bildirimi gönderir
```

Paylaşılan event sözleşmeleri:
- `StockDecreaseRequestedEvent`
- `StockDecreaseItemResultEvent`
- `OrderStatusUpdatedEvent`
- `SendNotificationEvent`

---

## 🧰 Kullanılan Teknolojiler

| Kategori | Teknoloji |
|----------|-----------|
| Runtime | **.NET 10** |
| Mesajlaşma | **RabbitMQ** + **MassTransit 8.3.6** |
| CQRS / Mediator | **MediatR 14.2.0** |
| Veritabanı | **PostgreSQL** |
| ORM | **EF Core 10** (`Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3`) |
| API | ASP.NET Core Web API (REST Controllers) |
| Container | **Docker** & **Docker Compose** |
| Mimari | Clean Architecture, CQRS, Event-Driven Microservices |

---

## ✨ Öne Çıkan Özellikler

- **Idempotent operasyonlar:** Hem sipariş oluşturma hem de stok düşürme işlemleri `IdempotencyKey` ile korunur. Aynı `IdempotencyKey` ile gelen tekrarlı istekler (retry, duplicate message vb.) yeniden işlenmez.
  - `OrderService`: `Orders` tablosunda `IdempotencyKey` üzerinde **unique index** ile aynı anahtarla birden fazla siparişin oluşması engellenir.
  - `StockService`: `StockTransactions` tablosunda `(IdempotencyKey, ProductId)` üzerinde index ile aynı stok düşürme işleminin tekrarı engellenir (`ExistsByIdempotencyKeyAsync`).
- **Asenkron & gevşek bağlı iletişim:** Servisler birbirini doğrudan çağırmaz; RabbitMQ üzerinden event yayınlar/tüketir. Bu sayede servisler bağımsız ölçeklenebilir ve dayanıklıdır.
- **Optimistic Locking (İyimser Kilitleme):** `StockService`'te `Stocks` tablosu, eşzamanlı stok güncellemelerinde yarış koşullarını (race condition) önlemek için **optimistic concurrency** ile korunur. EF Core'da shadow bir `Version` property'si `.IsRowVersion()` ile PostgreSQL'in `xmin` sistem sütununa maplenir (`StockConfiguration`). Aynı stok kaydını eşzamanlı güncelleyen işlemlerden biri, kayıt arada değiştiğinde `DbUpdateConcurrencyException` alır; böylece stok tutarlılığı kilit (pessimistic lock) kullanmadan korunur.
- **Merkezi hata yönetimi (Global Exception Handling):** `OrderService.Api`, `IExceptionHandler` implementasyonu olan `GlobalExceptionHandler` ile beslenen bir **exception middleware** kullanır (`AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()` + `app.UseExceptionHandler()`). Yakalanmayan tüm hatalar loglanır ve RFC 9110 uyumlu **ProblemDetails** formatında `500` yanıtına dönüştürülür; hata detayları yalnızca `Development` ortamında döner.
- **CQRS:** Uygulama katmanında Command/Handler ayrımı MediatR ile sağlanır.
- **Katmanlı bağımsızlık:** Domain katmanı framework bağımsızdır; test edilebilirlik ve sürdürülebilirlik yüksektir.

---

## 🛡 Dayanıklılık: Delegating Handler, Retry & Pipeline Behaviour

Platform, dağıtık sistemlerde kaçınılmaz olan geçici (transient) hataları ve gözlemlenebilirlik ihtiyacını **DelegatingHandler**'lar ve MediatR **PipelineBehaviour**'ları ile karşılar.

### Retry DelegatingHandler (StockService.Consumer)

`RetryDelegatingHandler`, `HttpClient` pipeline'ına takılan bir `DelegatingHandler`'dır ve servisler arası HTTP çağrılarında geçici hataları otomatik olarak yeniden dener:

- **Maksimum 3 deneme** (`MaxRetries = 3`).
- **Exponential backoff:** denemeler arası bekleme süresi `2^(attempt-1)` saniye → **1s, 2s**.
- Yalnızca **geçici hatalarda** retry yapar: `HttpRequestException`, timeout kaynaklı `TaskCanceledException` ve **5xx** (sunucu) yanıtları. `4xx` gibi kalıcı hatalarda ve kullanıcı tarafından iptal edilen (`CancellationToken`) isteklerde retry yapılmaz.
- DI'a `AddHttpClient<StockServiceHttpClient>(...).AddHttpMessageHandler<RetryDelegatingHandler>()` ile bağlanır.

```csharp
// StockService.Consumer/Program.cs
builder.Services.AddTransient<RetryDelegatingHandler>();
builder.Services.AddHttpClient<StockServiceHttpClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["StockServiceApi:BaseUrl"]);
})
.AddHttpMessageHandler<RetryDelegatingHandler>();
```

### Logging DelegatingHandler (NotificationService.Infrastructure)

`LoggingDelegatingHandler`, giden HTTP isteklerini ve dönen yanıtları (method, URI, status code, body) loglayan bir cross-cutting `DelegatingHandler`'dır. İlgili `HttpClient`'lara `AddHttpMessageHandler<LoggingDelegatingHandler>()` ile eklenir ve dış servis çağrılarının izlenebilirliğini sağlar.

### MediatR Pipeline Behaviour (StockService.Application)

`RequestResponseLoggingBehavior<TRequest, TResponse>`, MediatR'ın `IPipelineBehavior` arayüzünü implemente eder ve her command/query pipeline'ından geçen isteğin **payload**'ını ve dönen **response**'unu JSON olarak loglar. Bu sayede iş mantığına dokunmadan (SRP korunarak) merkezi loglama sağlanır.

```csharp
// StockService.Application/DependencyInjection.cs
services.AddTransient<
    IPipelineBehavior<DecreaseStockCommand, DecreaseStockResult>,
    RequestResponseLoggingBehavior<DecreaseStockCommand, DecreaseStockResult>>();
```

> Özetle: **DelegatingHandler**'lar HTTP sınırındaki dayanıklılık ve gözlemlenebilirliği (retry + logging), **PipelineBehaviour**'lar ise use-case sınırındaki cross-cutting concern'leri (request/response logging) üstlenir.

---

## 🌱 Seed (Örnek) Data

Uygulama ilk migration ile birlikte aşağıdaki örnek verileri veritabanına ekler.

**OrderService – Müşteri (`OrderCustomers`):**

| Alan | Değer |
|------|-------|
| Id | `a1b2c3d4-e5f6-7890-abcd-ef1234567890` |
| FullName | Kaan Öztürk |
| Email | test@customer.com |
| PhoneNumber | +90555000000 |

**StockService – Stoklar (`Stocks`):**

| Id | ProductId | Quantity | ReservedQuantity |
|----|-----------|----------|------------------|
| `3fa85f64-5717-4562-b3fc-1c963f66afaa` | `b2c3d4e5-f6a7-8901-bcde-f12345678901` | 100 | 0 |
| `3fa84f64-5717-4562-b3fc-1c963f66afaa` | `c3d4e5f6-a7b8-9012-cdef-123456789012` | 100 | 0 |

> Test siparişi oluştururken yukarıdaki `CustomerId` ve `ProductId` değerlerini kullanabilirsiniz.

---

## 🐳 Docker ile Ayağa Kaldırma

### Ön Gereksinimler

| Araç | Versiyon |
|------|----------|
| Docker Desktop | ≥ 4.x |
| .NET SDK | 10.x |
| dotnet-ef (global tool) | 10.x |

```powershell
# dotnet-ef global tool kurulumu (yoksa)
dotnet tool install --global dotnet-ef

# Güncelleme için
dotnet tool update --global dotnet-ef
```

### 1. EF Core Tools versiyonunu kontrol et

```powershell
dotnet ef --version
```

### 2. Postgres container'ı başlat

```powershell
docker compose up -d postgres
```

### 3. OrderService — Migration oluştur & veritabanını güncelle

```powershell
# Migration oluştur
dotnet ef migrations add UpdateSchema --project src/EcommercePlatform.OrderService.Infrastructure --startup-project src/EcommercePlatform.OrderService.Api --output-dir Persistence/Migrations

# Database update
dotnet ef database update --project src/EcommercePlatform.OrderService.Infrastructure --startup-project src/EcommercePlatform.OrderService.Api
```

### 4. StockService — Migration oluştur & veritabanını güncelle

```powershell
# Migration oluştur
dotnet ef migrations add UpdateSchema --project src/EcommercePlatform.StockService.Infrastructure --startup-project src/EcommercePlatform.StockService.Api --output-dir Persistence/Migrations

# Database update
dotnet ef database update --project src/EcommercePlatform.StockService.Infrastructure --startup-project src/EcommercePlatform.StockService.Api
```

### 5. NotificationService — Migration oluştur & veritabanını güncelle

```powershell
# Migration oluştur
dotnet ef migrations add UpdateSchema --project src/EcommercePlatform.NotificationService.Infrastructure --startup-project src/EcommercePlatform.NotificationService.Api --output-dir Persistence/Migrations

# Database update
dotnet ef database update --project src/EcommercePlatform.NotificationService.Infrastructure --startup-project src/EcommercePlatform.NotificationService.Api
```

### 6. Tüm servisleri başlat

```powershell
# Image'ları build edip tüm servisleri (API, Consumer, RabbitMQ, Postgres) başlat
docker compose up --build -d
```

---

## 🌐 Servis URL'leri

| Servis | Port | URL |
|--------|------|-----|
| OrderService API | 5000 | http://localhost:5000 |
| StockService API | 5001 | http://localhost:5001 |
| NotificationService API | 5002 | http://localhost:5002 |
| PostgreSQL | 5432 | localhost:5432 |
| RabbitMQ | 5672 | localhost:5672 |
| RabbitMQ Management UI | 15672 | http://localhost:15672 (guest/guest) |

---

## 📁 Proje Yapısı

```
src/
├── EcommercePlatform.Contracts/                  # Servisler arası paylaşılan event sözleşmeleri
│
├── EcommercePlatform.OrderService.Domain/
├── EcommercePlatform.OrderService.Application/
├── EcommercePlatform.OrderService.Infrastructure/
├── EcommercePlatform.OrderService.Api/
├── EcommercePlatform.OrderService.Consumer/
│
├── EcommercePlatform.StockService.Domain/
├── EcommercePlatform.StockService.Application/
├── EcommercePlatform.StockService.Infrastructure/
├── EcommercePlatform.StockService.Api/
├── EcommercePlatform.StockService.Consumer/
│
├── EcommercePlatform.NotificationService.Domain/
├── EcommercePlatform.NotificationService.Application/
├── EcommercePlatform.NotificationService.Infrastructure/
├── EcommercePlatform.NotificationService.Api/
└── EcommercePlatform.NotificationService.Consumer/
```
