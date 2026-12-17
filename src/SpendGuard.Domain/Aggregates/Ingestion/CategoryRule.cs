// =============================================================================
// File: CategoryRule.cs
// Mục đích: Định nghĩa Aggregate Root CategoryRule lưu quy tắc tự động gán danh mục theo từ khóa hoặc Regex (có giới hạn timeout chống ReDoS).
// Tác dụng: Phục vụ bộ máy Auto-Categorizer trong luồng Unified Ingestion Pipeline của SpendGuard, giúp tự học thói quen gán danh mục riêng của từng người dùng theo độ ưu tiên.
// =============================================================================

using System.Text.RegularExpressions;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.Aggregates.Ingestion;

public sealed class CategoryRule : AggregateRoot
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Pattern { get; private set; } = string.Empty;
    public RuleMatchType MatchType { get; private set; }
    public TransactionType? TargetTransactionType { get; private set; }
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }
    public int HitCount { get; private set; }
    public DateTimeOffset? LastMatchedAt { get; private set; }

    private CategoryRule()
    {
    }

    private CategoryRule(
        Guid id,
        Guid userId,
        Guid categoryId,
        string name,
        string pattern,
        RuleMatchType matchType,
        TransactionType? targetTransactionType,
        int priority) : base(id)
    {
        UserId = userId;
        CategoryId = categoryId;
        Name = name;
        Pattern = pattern;
        MatchType = matchType;
        TargetTransactionType = targetTransactionType;
        Priority = priority;
        IsActive = true;
        HitCount = 0;
    }

    public static CategoryRule Create(
        Guid userId,
        Guid categoryId,
        string name,
        string pattern,
        RuleMatchType matchType = RuleMatchType.Contains,
        TransactionType? targetTransactionType = null,
        int priority = 100)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (categoryId == Guid.Empty)
        {
            throw new DomainException("CategoryId is required.", "INVALID_CATEGORY_ID");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Rule name is required.", "INVALID_RULE_NAME");
        }

        ValidatePattern(pattern, matchType);
        if (priority < 0)
        {
            throw new DomainException("Priority cannot be negative.", "INVALID_PRIORITY");
        }

        return new CategoryRule(
            Guid.CreateVersion7(),
            userId,
            categoryId,
            name.Trim(),
            pattern.Trim(),
            matchType,
            targetTransactionType,
            priority);
    }

    public bool Matches(string? text, TransactionType? transactionType = null)
    {
        if (!IsActive || string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        if (TargetTransactionType.HasValue && transactionType.HasValue && TargetTransactionType.Value != transactionType.Value)
        {
            return false;
        }

        return MatchType switch
        {
            RuleMatchType.Contains => text.Contains(Pattern, StringComparison.OrdinalIgnoreCase),
            RuleMatchType.StartsWith => text.StartsWith(Pattern, StringComparison.OrdinalIgnoreCase),
            RuleMatchType.EndsWith => text.EndsWith(Pattern, StringComparison.OrdinalIgnoreCase),
            RuleMatchType.Exact => string.Equals(text.Trim(), Pattern, StringComparison.OrdinalIgnoreCase),
            RuleMatchType.Regex => Regex.IsMatch(text, Pattern, RegexOptions.IgnoreCase, RegexTimeout),
            _ => false
        };
    }

    public void RecordHit(DateTimeOffset matchedAt)
    {
        HitCount++;
        LastMatchedAt = matchedAt;
    }

    public void UpdatePattern(string pattern, RuleMatchType matchType, int priority, Guid? categoryId = null)
    {
        ValidatePattern(pattern, matchType);
        if (priority < 0)
        {
            throw new DomainException("Priority cannot be negative.", "INVALID_PRIORITY");
        }

        if (categoryId.HasValue)
        {
            if (categoryId.Value == Guid.Empty)
            {
                throw new DomainException("CategoryId cannot be empty.", "INVALID_CATEGORY_ID");
            }

            CategoryId = categoryId.Value;
        }

        Pattern = pattern.Trim();
        MatchType = matchType;
        Priority = priority;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static void ValidatePattern(string pattern, RuleMatchType matchType)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            throw new DomainException("Rule pattern is required.", "INVALID_RULE_PATTERN");
        }

        if (matchType == RuleMatchType.Regex)
        {
            try
            {
                _ = new Regex(pattern.Trim(), RegexOptions.IgnoreCase, RegexTimeout);
            }
            catch (ArgumentException ex)
            {
                throw new DomainException($"Invalid regex pattern '{pattern}'.", ex, "INVALID_REGEX");
            }
        }
    }
}
