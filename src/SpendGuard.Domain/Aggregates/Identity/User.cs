// =============================================================================
// File: User.cs
// Mục đích: Định nghĩa Aggregate Root User đại diện cho tài khoản người dùng, tiền tệ mặc định (VND) và múi giờ (mặc định Asia/Ho_Chi_Minh UTC+7).
// Tác dụng: Là gốc danh tính của Bounded Context Identity trong SpendGuard, đảm bảo mọi phép gộp ngày, chu kỳ lương và trigger khung giờ khuya quy đổi đúng theo múi giờ người dùng.
// =============================================================================

using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Identity;

public sealed class User : AggregateRoot
{
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string DefaultCurrency { get; private set; } = Money.DefaultCurrency;
    public string TimeZoneId { get; private set; } = "Asia/Ho_Chi_Minh";
    public string? TelegramChatId { get; private set; }
    public string? WebhookApiKeyHash { get; private set; }
    public string? MetadataJson { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    private User()
    {
    }

    private User(
        Guid id,
        string email,
        string displayName,
        string passwordHash,
        string defaultCurrency,
        string timeZoneId) : base(id)
    {
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        DefaultCurrency = defaultCurrency;
        TimeZoneId = timeZoneId;
        IsActive = true;
    }

    public static User Create(
        string email,
        string displayName,
        string passwordHash,
        string defaultCurrency = Money.DefaultCurrency,
        string timeZoneId = "Asia/Ho_Chi_Minh")
    {
        var normalizedEmail = ValidateEmail(email);
        var normalizedName = ValidateDisplayName(displayName);
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("Password hash is required.", "INVALID_PASSWORD_HASH");
        }

        var currency = Money.Zero(defaultCurrency).Currency;
        var tz = string.IsNullOrWhiteSpace(timeZoneId) ? "Asia/Ho_Chi_Minh" : timeZoneId.Trim();

        var user = new User(Guid.CreateVersion7(), normalizedEmail, normalizedName, passwordHash, currency, tz);
        user.RaiseDomainEvent(new UserRegisteredDomainEvent(user.Id, user.Email, user.DefaultCurrency));
        return user;
    }

    public void UpdateProfile(string displayName, string defaultCurrency, string timeZoneId)
    {
        DisplayName = ValidateDisplayName(displayName);
        DefaultCurrency = Money.Zero(defaultCurrency).Currency;
        if (!string.IsNullOrWhiteSpace(timeZoneId))
        {
            TimeZoneId = timeZoneId.Trim();
        }
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("Password hash is required.", "INVALID_PASSWORD_HASH");
        }

        PasswordHash = passwordHash;
    }

    public void RecordLogin(DateTimeOffset loggedInAt) => LastLoginAt = loggedInAt;

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public void BindTelegram(string chatId)
    {
        if (string.IsNullOrWhiteSpace(chatId))
        {
            throw new DomainException("TelegramChatId is required.", "INVALID_TELEGRAM_CHAT_ID");
        }

        TelegramChatId = chatId.Trim();
    }

    public void RotateWebhookApiKey(string newApiKeyHash)
    {
        if (string.IsNullOrWhiteSpace(newApiKeyHash))
        {
            throw new DomainException("Webhook API key hash is required.", "INVALID_API_KEY_HASH");
        }

        WebhookApiKeyHash = newApiKeyHash.Trim();
    }

    public void UpdateMetadata(string? metadataJson) => MetadataJson = metadataJson;

    private static string ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
        {
            throw new DomainException("A valid email address is required.", "INVALID_EMAIL");
        }

        return email.Trim().ToLowerInvariant();
    }

    private static string ValidateDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new DomainException("Display name is required.", "INVALID_DISPLAY_NAME");
        }

        return displayName.Trim();
    }
}
