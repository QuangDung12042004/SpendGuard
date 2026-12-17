// =============================================================================
// File: Tag.cs
// Mục đích: Định nghĩa Aggregate Root Tag quản lý nhãn gắn linh hoạt cho giao dịch với tên chuẩn hóa (NormalizedName) chống trùng lặp theo người dùng.
// Tác dụng: Tách bạch Tag khỏi Category theo thiết kế Zero-Rebuild của SpendGuard, hỗ trợ theo dõi chi phí theo sự kiện/chuyến đi (#DaLat, #Tet, #SplitBill) độc lập với danh mục chuẩn.
// =============================================================================

using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.Aggregates.Ledger;

public sealed class Tag : AggregateRoot
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string NormalizedName { get; private set; } = string.Empty;
    public string? ColorHex { get; private set; }

    private Tag()
    {
    }

    private Tag(Guid id, Guid userId, string name, string normalizedName, string? colorHex)
        : base(id)
    {
        UserId = userId;
        Name = name;
        NormalizedName = normalizedName;
        ColorHex = colorHex;
    }

    public static Tag Create(Guid userId, string name, string? colorHex = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        var (trimmed, normalized) = ValidateAndNormalize(name);
        return new Tag(Guid.CreateVersion7(), userId, trimmed, normalized, colorHex?.Trim());
    }

    public void Rename(string name, string? colorHex = null)
    {
        var (trimmed, normalized) = ValidateAndNormalize(name);
        Name = trimmed;
        NormalizedName = normalized;
        if (colorHex is not null)
        {
            ColorHex = colorHex.Trim();
        }
    }

    private static (string Trimmed, string Normalized) ValidateAndNormalize(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Tag name is required.", "INVALID_TAG_NAME");
        }

        var trimmed = name.Trim();
        return (trimmed, trimmed.ToUpperInvariant());
    }
}
