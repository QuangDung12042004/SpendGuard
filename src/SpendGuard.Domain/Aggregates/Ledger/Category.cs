// =============================================================================
// File: Category.cs
// Mục đích: Định nghĩa Aggregate Root Category quản lý cây danh mục thu/chi/chuyển khoản (hỗ trợ danh mục hệ thống và danh mục tùy chỉnh phân cấp cha-con).
// Tác dụng: Chuẩn hóa phân loại giao dịch trong sổ cái Ledger của SpendGuard, phân biệt chi tiêu thiết yếu (IsEssential) phục vụ tính toán ngân sách và phân tích rò rỉ tiền.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.Aggregates.Ledger;

public sealed class Category : AggregateRoot
{
    public Guid? UserId { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public CategoryType Type { get; private set; }
    public string? Icon { get; private set; }
    public string? ColorHex { get; private set; }
    public bool IsSystem { get; private set; }
    public bool IsEssential { get; private set; }
    public bool IsSensitive { get; private set; }
    public int SortOrder { get; private set; }

    private Category()
    {
    }

    private Category(
        Guid id,
        Guid? userId,
        Guid? parentCategoryId,
        string name,
        CategoryType type,
        string? icon,
        string? colorHex,
        bool isSystem,
        bool isEssential,
        bool isSensitive,
        int sortOrder) : base(id)
    {
        UserId = userId;
        ParentCategoryId = parentCategoryId;
        Name = name;
        Type = type;
        Icon = icon;
        ColorHex = colorHex;
        IsSystem = isSystem;
        IsEssential = isEssential;
        IsSensitive = isSensitive;
        SortOrder = sortOrder;
    }

    public static Category CreateSystem(
        string name,
        CategoryType type,
        bool isEssential = false,
        string? icon = null,
        string? colorHex = null,
        int sortOrder = 0,
        Guid? parentCategoryId = null,
        bool isSensitive = false,
        Guid? fixedId = null)
    {
        ValidateName(name);
        return new Category(
            fixedId ?? Guid.CreateVersion7(),
            null,
            parentCategoryId,
            name.Trim(),
            type,
            icon?.Trim(),
            colorHex?.Trim(),
            isSystem: true,
            isEssential: isEssential,
            isSensitive: isSensitive,
            sortOrder: sortOrder);
    }

    public static Category CreateCustom(
        Guid userId,
        string name,
        CategoryType type,
        bool isEssential = false,
        string? icon = null,
        string? colorHex = null,
        int sortOrder = 0,
        Guid? parentCategoryId = null,
        bool isSensitive = false)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required for custom categories.", "INVALID_USER_ID");
        }

        ValidateName(name);
        return new Category(
            Guid.CreateVersion7(),
            userId,
            parentCategoryId,
            name.Trim(),
            type,
            icon?.Trim(),
            colorHex?.Trim(),
            isSystem: false,
            isEssential: isEssential,
            isSensitive: isSensitive,
            sortOrder: sortOrder);
    }

    public void UpdateDetails(
        string name,
        bool isEssential,
        string? icon = null,
        string? colorHex = null,
        int sortOrder = 0,
        bool? isSensitive = null)
    {
        ValidateName(name);
        Name = name.Trim();
        IsEssential = isEssential;
        if (isSensitive.HasValue)
        {
            IsSensitive = isSensitive.Value;
        }

        Icon = icon?.Trim();
        ColorHex = colorHex?.Trim();
        SortOrder = sortOrder;
    }

    public void SetSensitive(bool isSensitive) => IsSensitive = isSensitive;

    public void ChangeParent(Guid? parentCategoryId)
    {
        if (parentCategoryId.HasValue && parentCategoryId.Value == Id)
        {
            throw new DomainException("A category cannot be its own parent.", "SELF_PARENT_CATEGORY");
        }

        ParentCategoryId = parentCategoryId;
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Category name is required.", "INVALID_CATEGORY_NAME");
        }
    }
}
