// =============================================================================
// File: Money.cs
// Mục đích: Định nghĩa Value Object bất biến Money kết hợp số tiền (decimal) và mã tiền tệ ISO-4217 (mặc định VND) cùng các phép toán an toàn.
// Tác dụng: Áp dụng cơ chế tiền tệ chuẩn xác (ánh xạ OwnsOne với DECIMAL(18,2), nghiêm cấm FLOAT/DOUBLE) và chặn cộng/trừ khác loại tiền tệ nhằm đảm bảo độ chính xác tuyệt đối cho sổ cái SpendGuard.
// =============================================================================

using System.Globalization;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.ValueObjects;

/// <summary>
/// Immutable monetary value object pairing an amount with an ISO-4217 currency code.
/// </summary>
public sealed record Money : IComparable<Money>
{
    public const string DefaultCurrency = "VND";

    private static readonly HashSet<string> ZeroDecimalCurrencies =
    [
        "VND", "JPY", "KRW"
    ];

    public decimal Amount { get; private init; }
    public string Currency { get; private init; } = DefaultCurrency;

    private Money()
    {
    }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency = DefaultCurrency)
    {
        var normalizedCurrency = NormalizeCurrency(currency);
        return new Money(amount, normalizedCurrency);
    }

    public static Money Zero(string currency = DefaultCurrency) =>
        Create(0m, currency);

    public bool IsZero => Amount == 0m;
    public bool IsPositive => Amount > 0m;
    public bool IsNegative => Amount < 0m;

    public Money EnsureNonNegative()
    {
        if (IsNegative)
        {
            throw new DomainException("Monetary amount cannot be negative.", "NEGATIVE_MONEY");
        }

        return this;
    }

    public void EnsureSameCurrency(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (!string.Equals(Currency, other.Currency, StringComparison.Ordinal))
        {
            throw new DomainException(
                $"Currency mismatch: cannot operate on '{Currency}' and '{other.Currency}'.",
                "CURRENCY_MISMATCH");
        }
    }

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public Money Multiply(decimal factor) =>
        new(Amount * factor, Currency);

    public Money Negate() =>
        new(-Amount, Currency);

    public Money Abs() =>
        new(Math.Abs(Amount), Currency);

    public Money Round(int decimals = 2) =>
        new(Math.Round(Amount, decimals, MidpointRounding.AwayFromZero), Currency);

    public int CompareTo(Money? other)
    {
        if (other is null)
        {
            return 1;
        }

        EnsureSameCurrency(other);
        return Amount.CompareTo(other.Amount);
    }

    public static Money operator +(Money left, Money right) => left.Add(right);
    public static Money operator -(Money left, Money right) => left.Subtract(right);
    public static Money operator -(Money value) => value.Negate();
    public static Money operator *(Money left, decimal factor) => left.Multiply(factor);
    public static Money operator *(decimal factor, Money right) => right.Multiply(factor);
    public static bool operator >(Money left, Money right) => left.CompareTo(right) > 0;
    public static bool operator <(Money left, Money right) => left.CompareTo(right) < 0;
    public static bool operator >=(Money left, Money right) => left.CompareTo(right) >= 0;
    public static bool operator <=(Money left, Money right) => left.CompareTo(right) <= 0;

    public override string ToString()
    {
        var format = ZeroDecimalCurrencies.Contains(Currency) ? "N0" : "N2";
        return $"{Amount.ToString(format, CultureInfo.InvariantCulture)} {Currency}";
    }

    private static string NormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException("Currency code is required.", "INVALID_CURRENCY");
        }

        var normalized = currency.Trim().ToUpperInvariant();
        if (normalized.Length != 3 || !normalized.All(char.IsAsciiLetter))
        {
            throw new DomainException(
                $"Currency code '{currency}' must be a 3-letter ISO-4217 code.",
                "INVALID_CURRENCY");
        }

        return normalized;
    }
}
