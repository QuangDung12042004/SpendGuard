<div align="center">

# 🛡️ SpendGuard — Tỉnh Tiền

**"Tính tiền 0 chạm — Tỉnh táo trước khi chốt đơn."**

Hệ thống quản lý dòng tiền & trợ lý kiểm soát chi tiêu cá nhân hóa thuần túy, xây dựng trên nền tảng **Clean Architecture (.NET 10)** kết hợp **Enterprise DDD** theo chuẩn [`ardalis/CleanArchitecture`](https://github.com/ardalis/CleanArchitecture).

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture%20%2B%20DDD-0EA5E9?style=for-the-badge)](#kiến-trúc--công-nghệ)
[![API](https://img.shields.io/badge/API-FastEndpoints%20%2B%20Scalar-10B981?style=for-the-badge)](#danh-sách-api-phase-1)
[![Database](https://img.shields.io/badge/EF%20Core-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](#6-cơ-chế-phòng-thủ-dữ-liệu-zero-rebuild)
[![Tests](https://img.shields.io/badge/Tests-27%2F27%20Passed-22C55E?style=for-the-badge)](#khởi-chạy--kiểm-thử-nhanh)

[3 Trụ cột](#-3-trụ-cột-khác-biệt-hóa-anti-big-app) •
[Kiến trúc](#-kiến-trúc--công-nghệ) •
[Cấu trúc Solution](#-cấu-trúc-solution-spendguardsln) •
[Core Engines](#-core-engines--công-thức-cốt-lõi) •
[API Phase 1](#-danh-sách-api-phase-1) •
[Khởi chạy](#-khởi-chạy--kiểm-thử-nhanh)

</div>

---

## 🎯 3 Trụ cột Khác biệt hóa ("Anti-Big-App")

| Trụ cột | Cơ chế giải quyết |
| :--- | :--- |
| **1. Invisible Capture** *(Chống mở app)* | Ghi chép **0 chạm** qua `NotificationListenerService` (Android), Apple Shortcuts (iOS), hoặc Email; ghi tiền mặt **3 giây** qua Telegram Bot (`"com tam 45k"`). Hỗ trợ cân đối ví 1 chạm (**Quick Reconcile**). |
| **2. Pre-Spend Impulse Shield** *(Khiên chặn chốt đơn)* | Can thiệp **trước khi quẹt thẻ**: quy đổi giá món đồ sang **số giờ lao động thật**, mức tụt hạn mức mỗi ngày và số ngày trễ mục tiêu. Bấm *"Thôi không mua"* sẽ cộng tiền vào **Quỹ Nhịn Thành Công**. |
| **3. Contextual Roast Engine** *(0đ phí API)* | Phản hồi cá tính (*Lịch sự* / *Cà khịa nhẹ* / *Mỏ hỗn tối đa*) từ **dữ liệu hành vi thật**, chạy hoàn toàn rule-based bằng tổ hợp câu 3 mảnh (độ trễ `< 10ms`, chi phí `0đ`, Cooldown 14 ngày). |

> [!IMPORTANT]
> **Ranh giới Pháp lý & Privacy-First:** SpendGuard **không** làm trung gian thanh toán, **không** yêu cầu mật khẩu Internet Banking hay OTP, **không** xin quyền `READ_SMS` (chỉ nhận thông báo cục bộ / Shortcut / Webhook), và chỉ lưu tối đa **4 chữ số cuối** tài khoản để nhận diện ví.

---

## 🧱 Kiến trúc & Công nghệ

### Tech Stack

| Thành phần | Công nghệ / Thư viện |
| :--- | :--- |
| **Runtime & Ngôn ngữ** | `.NET 10` (`net10.0`, `Nullable=enable`, `TreatWarningsAsErrors=true`, Central Package Management) |
| **Kiến trúc** | Clean Architecture + Enterprise DDD (`ardalis/CleanArchitecture`) |
| **API & CQRS** | `FastEndpoints` (REPR Pattern) + `Mediator` (Source Generator) + `FluentValidation` |
| **Data Access** | `EF Core 10` (SQL Server Code-First) + `IUnitOfWork` (Atomic Transaction) + `Ardalis.Specification` |
| **OpenAPI & Docs** | `FastEndpoints.Swagger` + `Scalar.AspNetCore` |
| **Caching** | `IMemoryCache` cho `ParserTemplate` & `roast-templates.json` |
| **Testing** | `xUnit` + `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory<Program>`) |

### Luồng Phụ thuộc & Unified Ingestion Pipeline

```mermaid
flowchart LR
    Web["SpendGuard.Web<br/>(FastEndpoints, Auth, Scalar)"] --> UseCases["SpendGuard.UseCases<br/>(CQRS, Engines, Specs)"]
    Infra["SpendGuard.Infrastructure<br/>(EF Core, UnitOfWork, Cache)"] --> UseCases
    UseCases --> Domain["SpendGuard.Domain<br/>(Entities, Money, Events)"]
    Infra --> Domain
```

```mermaid
flowchart LR
    A["Notification / Shortcut / Telegram / Web"] --> B["POST /api/v1/ingest"]
    B --> C["NaturalTextParser"]
    C --> D["Dedupe & Transfer Matcher"]
    D --> E["Auto-Categorizer"]
    E --> F["Ledger & DailyLimitCalculator"]
    F --> G["ContextualRoastEngine"]
```

---

## 📂 Cấu trúc Solution (`SpendGuard.sln`)

```text
SpendGuard/
├── Directory.Build.props                 # Cấu hình MSBuild chung (net10.0, Nullable, TreatWarningsAsErrors)
├── Directory.Packages.props              # Central Package Management (CPM) quản lý version tập trung
├── SpendGuard.sln
├── src/
│   ├── SpendGuard.Domain/                # Tầng Domain thuần (0 phụ thuộc NuGet)
│   │   ├── Primitives/                   # Entity, AuditableEntity, AggregateRoot, ISoftDeletable, IDomainEvent, DomainException
│   │   ├── ValueObjects/                 # Money (bất biến, ISO-4217)
│   │   ├── Enums/                        # FinanceEnums (5 nhóm nghiệp vụ)
│   │   ├── Events/                       # 16 Domain Events (FinanceDomainEvents)
│   │   └── Aggregates/                   # 5 Bounded Contexts: Identity, Ledger, Planning, Ingestion, Behavioral
│   ├── SpendGuard.UseCases/              # Tầng Application (CQRS + Core Engines + Abstractions)
│   │   ├── Abstractions/                 # IRepository<T>, IReadRepository<T>, IUnitOfWork, IDomainEventDispatcher, ...
│   │   ├── Behaviors/                    # ValidationBehavior<TMessage, TResponse> (FluentValidation pipeline)
│   │   ├── Engines/                      # NaturalTextParser, DailyLimitCalculator, ContextualRoastEngine (stubs)
│   │   ├── Features/                     # 5 vertical slices Phase 1 (Commands, Queries, DTOs, Validators, Handlers)
│   │   └── Specifications/               # Ardalis.Specification queries
│   ├── SpendGuard.Infrastructure/        # Tầng Hạ tầng kỹ thuật
│   │   ├── Data/                         # AppDbContext (15 DbSets), EfRepository<T>, UnitOfWork, AuditableEntityInterceptor, DatabaseSeeder
│   │   ├── Data/Configurations/          # 15 Fluent API IEntityTypeConfiguration<T> + MoneyConfigurationExtensions
│   │   ├── Caching/                      # MemoryParserTemplateProvider, JsonRoastTemplateProvider
│   │   ├── Events/                       # DomainEventDispatcher
│   │   ├── External/Telegram/            # TelegramNotificationService
│   │   └── Resources/                    # roast-templates.json (kho mảnh thoại 3 phần)
│   └── SpendGuard.Web/                   # Tầng Web API (Entry Point)
│       ├── Configurations/               # ServiceConfigs (DI), MiddlewareConfig (FastEndpoints, Swagger, Scalar)
│       ├── Endpoints/                    # 5 FastEndpoints REPR Phase 1 + GET /health
│       ├── Middleware/                   # ApiKeyAuthenticationMiddleware (X-Api-Key)
│       ├── Services/                     # CurrentUserService
│       └── Program.cs
└── tests/
    ├── SpendGuard.UnitTests/             # 24 unit tests kiểm chứng toàn bộ Domain invariants & events
    ├── SpendGuard.IntegrationTests/      # 2 integration tests (DI wiring & EF Core SQL Server 15-table DDL check)
    └── SpendGuard.FunctionalTests/       # 1 functional test (WebApplicationFactory<Program> -> GET /health)
```

### 5 Bounded Contexts trong `SpendGuard.Domain`

| Bounded Context | Entities / Aggregates | Trách nhiệm chính |
| :--- | :--- | :--- |
| **1. Identity** | `User`, `BudgetProfile` | Tài khoản, múi giờ (`Asia/Ho_Chi_Minh`), ngày chốt lương (`1..28`), hạn mức ngày, cấu hình Roast & Cooling-off. |
| **2. Ledger** | `Wallet`, `Category`, `Tag`, `TransactionTag`, `Transaction` | Sổ cái đa ví (hỗ trợ `CreditCard`), danh mục cha–con (`IsSensitive`), giao dịch Thu/Chi/Chuyển khoản, gắn `#Tag`, hủy `Void`. |
| **3. Planning** | `CategoryBudget`, `SavingsGoal`, `RecurringRule` | Hạn mức danh mục tự học **EMA**, hũ tiết kiệm & Quỹ Nhịn Thành Công, hóa đơn/lương định kỳ. |
| **4. Ingestion** | `IngestionLog`, `CategoryRule`, `ParserTemplate` | Truy vết payload gốc & độ tin cậy parse, rule phân loại tự học (`Contains`/`Regex`), kho Regex ngân hàng cập nhật nóng. |
| **5. Behavioral** | `ImpulseCheck`, `UserRoastHistory` | Khiên chặn chốt đơn (`CoolingOff` 24h, ghi nhận `Resisted`/`Purchased`), lịch sử Roast (Cooldown 14 ngày). |

### 6 Cơ chế Phòng thủ Dữ liệu ("Zero-Rebuild")

1. **Tiền tệ chuẩn xác (`Money`):** Ánh xạ phẳng qua `OwnsOne` với `DECIMAL(18,2)` và `Currency CHAR(3)`; tỷ giá dùng `DECIMAL(18,6)` — tuyệt đối không dùng `FLOAT`/`DOUBLE`.
2. **Soft Delete toàn cục:** Mọi thực thể kế thừa `AuditableEntity` triển khai `ISoftDeletable`, tự động chặn xóa cứng qua `AuditableEntityInterceptor` và lọc toàn cục `e => !e.IsDeleted` trong `AppDbContext`.
3. **Optimistic Concurrency:** Cột `RowVersion` trên `Wallet` và `SavingsGoal` chống race condition khi nhiều thông báo ngân hàng đổ về cùng lúc.
4. **Domain Events:** 16 sự kiện nghiệp vụ tách biệt giúp mở rộng tính năng phản ứng mà không sửa code lõi.
5. **Tách `Tag` khỏi `Category`:** Theo dõi chi tiêu theo sự kiện/chuyến đi (`#DaLat`, `#Tet`) độc lập với danh mục chuẩn.
6. **Cột mở rộng `MetadataJson`:** Lưu mã tham chiếu ngân hàng và dữ liệu phụ trợ linh hoạt mà không phải đập bảng.

---

## ⚙️ Core Engines & Công thức Cốt lõi

- **Ngân sách biến đổi khả dụng ($B_{var}$):** $B_{var} = I_{net} - F - S_{target}$ (khóa định phí và mục tiêu tiết kiệm ngay đầu kỳ lương).
- **Hạn mức an toàn hôm nay (`Daily Safe-to-Spend`):** Phân bổ động theo trọng số ngày thường ($w_{wd} = 1.0$) và cuối tuần ($w_{we} = 1.5$):
  $$DailyLimit_{today} = (B_{var} - E_{spent}) \times \frac{w_{today}}{\sum_{i=today}^{end} w_i}$$
- **Chỉ số Tốc độ Tiêu (`Burn Rate Index - BRI`):** So sánh % ngân sách đã tiêu với % số ngày chu kỳ đã trôi qua (`< 0.85` Xanh lá • `0.85–1.05` Xanh dương • `1.06–1.25` Vàng cam • `> 1.25` Đỏ báo động).
- **Tự học danh mục (EMA):** $W_{new} = \alpha \cdot Actual_{last\_month} + (1 - \alpha) \cdot W_{old}$ với $\alpha = 0.3$ (loại trừ giao dịch `IsOutlier`).
- **6 Tín hiệu Roast Engine:** `BURN_RATE_RED` → `LATE_NIGHT` (`22:00–03:00`) → `PAYDAY_SPLURGE` → `REPEAT_HABIT` → `WORK_HOURS` → `GOOD_STREAK` (cấm tuyệt đối trên danh mục `IsSensitive = true`).

---

## 🔌 Danh sách API (Phase 1)

| Method & Route | Chức năng chính | Trạng thái khung |
| :--- | :--- | :--- |
| `GET /health` | Health check dịch vụ ASP.NET Core | Hoạt động (`200 OK`) |
| `POST /api/v1/ingest` | Cổng nạp hợp nhất (Notification, iOS Shortcut, Telegram, Web Quick-Add) | FastEndpoints REPR stub |
| `POST /api/v1/shield/simulate` | Mô phỏng tác động trước khi mua (giờ làm việc, tụt Daily Limit, trễ mục tiêu) | FastEndpoints REPR stub |
| `POST /api/v1/shield/{checkId}/decide` | Chốt quyết định Khiên chặn: `Resisted`, `CoolingOff` (24h), hoặc `Bought` | FastEndpoints REPR stub |
| `POST /api/v1/wallets/{walletId}/reconcile` | Cân đối ví 1 chạm khi lệch tiền mặt | FastEndpoints REPR stub |
| `GET /api/v1/dashboard/today` | Màn hình 3 giây: Hạn mức hôm nay, BRI, Quỹ Nhịn Thành Công, số dư ví | FastEndpoints REPR stub |

---

## 🚀 Khởi chạy & Kiểm thử Nhanh

### Yêu cầu môi trường
- [.NET 10 SDK](https://dotnet.microsoft.com/) (hoặc .NET 11 SDK kèm targeting pack `net10.0`)
- SQL Server / SQL Server LocalDB (khi chạy Migration & kết nối DB thật)

### Lệnh Restore, Build & Test

```powershell
# 1. Tải toàn bộ NuGet packages theo Directory.Packages.props
dotnet restore SpendGuard.sln

# 2. Biên dịch toàn bộ solution (0 warnings, TreatWarningsAsErrors=true)
dotnet build SpendGuard.sln --no-restore

# 3. Chạy toàn bộ 27 tests (Unit + Integration + Functional)
dotnet test SpendGuard.sln --no-build --verbosity normal

# 4. Khởi chạy Web API (Development mode kèm Swagger & Scalar)
dotnet run --project src/SpendGuard.Web/SpendGuard.Web.csproj
```

Khi chạy ở môi trường `Development`, bạn có thể truy cập:
- **Health Check:** `GET /health`
- **Scalar API Reference:** `/scalar/v1`
- **Swagger / OpenAPI JSON:** `/swagger/v1/swagger.json`

> [!TIP]
> Không lưu chuỗi kết nối thật hay `BotToken` / `ApiKey` vào `appsettings.json`. Hãy cấu hình qua `dotnet user-secrets` trong `src/SpendGuard.Web` hoặc biến môi trường.

---

## 🗺️ Lộ trình Triển khai

- [x] **Khung chuẩn & Domain Model:** Dựng solution chuẩn `ardalis/CleanArchitecture`, hoàn thiện 15 Entities + Value Object `Money` + 16 Domain Events, cấu hình `AppDbContext` + 15 Fluent API + `UnitOfWork` + `ValidationBehavior` + 5 FastEndpoints REPR stubs + 27/27 tests pass.
- [ ] **Phase 1 — MVP "Dùng thật trong 2 tuần":** Tạo EF Core Migrations đầu tiên, cài đặt chi tiết 3 Core Engines, hoàn thiện 5 API cốt lõi, kết nối Telegram Bot & iOS Shortcuts.
- [ ] **Phase 2 — Tự động hóa Mobile:** App Android (`NotificationListenerService`), kích hoạt `RecurringRule`, OCR hóa đơn và thông báo chốt sổ 21:00.
- [ ] **Phase 3 — Cá nhân hóa chuyên sâu:** Background Job chạy EMA 90 ngày tự điều chỉnh `CategoryBudget`, bản đồ rò rỉ tiền (Need vs Want) và Share Card.
