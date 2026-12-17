// =============================================================================
// File: ParserTemplate.cs
// Mục đích: Định nghĩa Aggregate Root ParserTemplate chứa mẫu Regex nhận diện người gửi và bóc tách số tiền từ thông báo/biên lai ngân hàng hoặc ví điện tử.
// Tác dụng: Cung cấp kho mẫu phân tích có thể cập nhật nóng (nạp vào IMemoryCache) giúp SpendGuard thực hiện "Invisible Capture 0 chạm" mà không cần deploy lại hệ thống.
// =============================================================================

using System.Text.RegularExpressions;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Ingestion;

public sealed class ParserTemplate : AggregateRoot
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    public Guid? UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string InstitutionName { get; private set; } = string.Empty;
    public IngestionChannel Channel { get; private set; }
    public string SenderPattern { get; private set; } = string.Empty;
    public string RegexPattern { get; private set; } = string.Empty;
    public string DefaultCurrency { get; private set; } = Money.DefaultCurrency;
    public TransactionType DefaultTransactionType { get; private set; }
    public int Priority { get; private set; }
    public bool IsActive { get; private set; }
    public int Version { get; private set; }

    private ParserTemplate()
    {
    }

    private ParserTemplate(
        Guid id,
        Guid? userId,
        string name,
        string institutionName,
        IngestionChannel channel,
        string senderPattern,
        string regexPattern,
        string defaultCurrency,
        TransactionType defaultTransactionType,
        int priority) : base(id)
    {
        UserId = userId;
        Name = name;
        InstitutionName = institutionName;
        Channel = channel;
        SenderPattern = senderPattern;
        RegexPattern = regexPattern;
        DefaultCurrency = defaultCurrency;
        DefaultTransactionType = defaultTransactionType;
        Priority = priority;
        IsActive = true;
        Version = 1;
    }

    public static ParserTemplate Create(
        string name,
        string institutionName,
        IngestionChannel channel,
        string senderPattern,
        string regexPattern,
        string defaultCurrency = Money.DefaultCurrency,
        TransactionType defaultTransactionType = TransactionType.Expense,
        int priority = 100,
        Guid? userId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Template name is required.", "INVALID_TEMPLATE_NAME");
        }

        if (string.IsNullOrWhiteSpace(institutionName))
        {
            throw new DomainException("Institution name is required.", "INVALID_INSTITUTION_NAME");
        }

        ValidateRegex(senderPattern, "SenderPattern");
        ValidateRegex(regexPattern, "RegexPattern");

        if (priority < 0)
        {
            throw new DomainException("Priority cannot be negative.", "INVALID_PRIORITY");
        }

        var currency = Money.Zero(defaultCurrency).Currency;

        return new ParserTemplate(
            Guid.CreateVersion7(),
            userId,
            name.Trim(),
            institutionName.Trim(),
            channel,
            senderPattern.Trim(),
            regexPattern.Trim(),
            currency,
            defaultTransactionType,
            priority);
    }

    public bool MatchesSender(string sender)
    {
        if (!IsActive || string.IsNullOrWhiteSpace(sender))
        {
            return false;
        }

        return Regex.IsMatch(sender, SenderPattern, RegexOptions.IgnoreCase, RegexTimeout);
    }

    public void UpdatePattern(string senderPattern, string regexPattern, int priority)
    {
        ValidateRegex(senderPattern, "SenderPattern");
        ValidateRegex(regexPattern, "RegexPattern");

        if (priority < 0)
        {
            throw new DomainException("Priority cannot be negative.", "INVALID_PRIORITY");
        }

        SenderPattern = senderPattern.Trim();
        RegexPattern = regexPattern.Trim();
        Priority = priority;
        Version++;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static void ValidateRegex(string pattern, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            throw new DomainException($"{fieldName} is required.", "INVALID_REGEX");
        }

        try
        {
            _ = new Regex(pattern.Trim(), RegexOptions.IgnoreCase, RegexTimeout);
        }
        catch (ArgumentException ex)
        {
            throw new DomainException($"Invalid regex in {fieldName}: '{pattern}'.", ex, "INVALID_REGEX");
        }
    }
}
