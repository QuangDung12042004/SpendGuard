// =============================================================================
// File: DatabaseSeeder.cs
// Mục đích: Khởi tạo dữ liệu gốc (idempotent seed) cho 10 danh mục hệ thống mặc định (có cờ IsSensitive) và mẫu Regex ngân hàng Việt Nam.
// Tác dụng: Giúp SpendGuard sẵn sàng phân loại giao dịch, khóa cà khịa danh mục nhạy cảm và bóc tách biến động số dư ngay sau Migration.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using SpendGuard.Domain.Aggregates.Ingestion;
using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Enums;

namespace SpendGuard.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public static readonly Guid FoodDailyCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid CoffeeMilkTeaCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid ShoppingCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid TransportCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000004");
    public static readonly Guid EntertainmentCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000005");
    public static readonly Guid HousingBillsCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000006");
    public static readonly Guid HealthcareCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000007");
    public static readonly Guid FamilyCharityCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000008");
    public static readonly Guid EducationCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000009");
    public static readonly Guid UncategorizedCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000010");

    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        await SeedSystemCategoriesAsync(dbContext, cancellationToken);
        await SeedDefaultParserTemplatesAsync(dbContext, cancellationToken);
    }

    private static async Task SeedSystemCategoriesAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        var existingIds = await dbContext.Categories
            .IgnoreQueryFilters()
            .Where(c => c.IsSystem)
            .Select(c => c.Id)
            .ToHashSetAsync(cancellationToken);

        var defaults = new[]
        {
            Category.CreateSystem("Ăn uống hằng ngày", CategoryType.Expense, isEssential: true, icon: "utensils", colorHex: "#22C55E", sortOrder: 1, isSensitive: false, fixedId: FoodDailyCategoryId),
            Category.CreateSystem("Cà phê & Trà sữa", CategoryType.Expense, isEssential: false, icon: "coffee", colorHex: "#F59E0B", sortOrder: 2, isSensitive: false, fixedId: CoffeeMilkTeaCategoryId),
            Category.CreateSystem("Mua sắm & TMĐT", CategoryType.Expense, isEssential: false, icon: "shopping-bag", colorHex: "#EC4899", sortOrder: 3, isSensitive: false, fixedId: ShoppingCategoryId),
            Category.CreateSystem("Đi lại & Xăng xe", CategoryType.Expense, isEssential: true, icon: "car", colorHex: "#3B82F6", sortOrder: 4, isSensitive: false, fixedId: TransportCategoryId),
            Category.CreateSystem("Giải trí & Hẹn hò", CategoryType.Expense, isEssential: false, icon: "gamepad-2", colorHex: "#A855F7", sortOrder: 5, isSensitive: false, fixedId: EntertainmentCategoryId),
            Category.CreateSystem("Tiền nhà & Hóa đơn", CategoryType.Expense, isEssential: true, icon: "home", colorHex: "#64748B", sortOrder: 6, isSensitive: true, fixedId: HousingBillsCategoryId),
            Category.CreateSystem("Y tế & Sức khỏe", CategoryType.Expense, isEssential: true, icon: "heart-pulse", colorHex: "#EF4444", sortOrder: 7, isSensitive: true, fixedId: HealthcareCategoryId),
            Category.CreateSystem("Gia đình & Hiếu hỉ", CategoryType.Expense, isEssential: true, icon: "users", colorHex: "#14B8A6", sortOrder: 8, isSensitive: true, fixedId: FamilyCharityCategoryId),
            Category.CreateSystem("Học tập & Phát triển", CategoryType.Expense, isEssential: true, icon: "graduation-cap", colorHex: "#6366F1", sortOrder: 9, isSensitive: true, fixedId: EducationCategoryId),
            Category.CreateSystem("Chưa phân loại", CategoryType.Expense, isEssential: false, icon: "help-circle", colorHex: "#94A3B8", sortOrder: 99, isSensitive: true, fixedId: UncategorizedCategoryId)
        };

        var missing = defaults.Where(c => !existingIds.Contains(c.Id)).ToList();
        if (missing.Count > 0)
        {
            await dbContext.Categories.AddRangeAsync(missing, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task SeedDefaultParserTemplatesAsync(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        var existingNames = await dbContext.ParserTemplates
            .IgnoreQueryFilters()
            .Where(t => t.UserId == null)
            .Select(t => t.Name)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, cancellationToken);

        var templates = new[]
        {
            ParserTemplate.Create(
                "VCB_NOTI_V1",
                "Vietcombank",
                IngestionChannel.PushNotification,
                @"(Vietcombank|VCB)",
                @"(?<sign>[+-])\s*(?<amount>[\d,\.]+)\s*VND",
                priority: 10),
            ParserTemplate.Create(
                "TCB_NOTI_V1",
                "Techcombank",
                IngestionChannel.PushNotification,
                @"(Techcombank|TCB)",
                @"(?<sign>[+-])\s*(?<amount>[\d,\.]+)\s*(VND|đ)",
                priority: 20),
            ParserTemplate.Create(
                "MB_NOTI_V1",
                "MBBank",
                IngestionChannel.PushNotification,
                @"(MBBank|MB\s*Bank|MB)",
                @"(?<sign>[+-])\s*(?<amount>[\d,\.]+)\s*VND",
                priority: 30),
            ParserTemplate.Create(
                "MOMO_NOTI_V1",
                "MoMo",
                IngestionChannel.PushNotification,
                @"(MoMo|Ví\s*MoMo)",
                @"(?<sign>[+-])?\s*(?<amount>[\d,\.]+)\s*(đ|VND)",
                priority: 40)
        };

        var missing = templates.Where(t => !existingNames.Contains(t.Name)).ToList();
        if (missing.Count > 0)
        {
            await dbContext.ParserTemplates.AddRangeAsync(missing, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
