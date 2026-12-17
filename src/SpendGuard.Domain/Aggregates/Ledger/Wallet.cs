// =============================================================================
// File: Wallet.cs
// Mục đích: Định nghĩa Aggregate Root Wallet quản lý số dư đa ví (Tiền mặt, Ngân hàng, Ví điện tử, Thẻ tín dụng với CreditLimit) và các thao tác Debit/Credit/AdjustBalance.
// Tác dụng: Bảo vệ bất biến số dư sổ cái (chặn âm ví thường, chặn vượt hạn mức CreditCard, lưu 4 số cuối AccountMask) và phát sự kiện biến động số dư trong SpendGuard.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Ledger;

public sealed class Wallet : AggregateRoot
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public WalletType Type { get; private set; }
    public Money Balance { get; private set; } = Money.Zero();
    public Money? CreditLimit { get; private set; }
    public string? InstitutionName { get; private set; }
    public string? AccountMask { get; private set; }
    public bool IncludeInNetWorth { get; private set; }
    public bool IsArchived { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public string? MetadataJson { get; private set; }

    private Wallet()
    {
    }

    private Wallet(
        Guid id,
        Guid userId,
        string name,
        WalletType type,
        Money initialBalance,
        Money? creditLimit,
        string? institutionName,
        string? accountMask,
        bool includeInNetWorth) : base(id)
    {
        UserId = userId;
        Name = name;
        Type = type;
        Balance = initialBalance;
        CreditLimit = creditLimit;
        InstitutionName = institutionName;
        AccountMask = accountMask;
        IncludeInNetWorth = includeInNetWorth;
        IsArchived = false;
    }

    public static Wallet Create(
        Guid userId,
        string name,
        WalletType type,
        Money initialBalance,
        Money? creditLimit = null,
        string? institutionName = null,
        string? accountMask = null,
        bool includeInNetWorth = true)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Wallet name is required.", "INVALID_WALLET_NAME");
        }

        ArgumentNullException.ThrowIfNull(initialBalance);
        if (type != WalletType.CreditCard)
        {
            initialBalance.EnsureNonNegative();
        }

        if (creditLimit is not null)
        {
            creditLimit.EnsureSameCurrency(initialBalance);
            creditLimit.EnsureNonNegative();
        }

        var wallet = new Wallet(
            Guid.CreateVersion7(),
            userId,
            name.Trim(),
            type,
            initialBalance,
            creditLimit,
            institutionName?.Trim(),
            accountMask?.Trim(),
            includeInNetWorth);

        wallet.RaiseDomainEvent(new WalletCreatedDomainEvent(
            wallet.Id,
            wallet.UserId,
            wallet.Name,
            wallet.Balance));

        return wallet;
    }

    public void Debit(Money amount, string reason = "Debit", bool allowOverdraft = false)
    {
        EnsureNotArchived();
        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Debit amount must be positive.", "INVALID_DEBIT_AMOUNT");
        }

        var previous = Balance;
        var next = Balance - amount;

        if (Type == WalletType.CreditCard)
        {
            var maxDebt = CreditLimit is not null ? -CreditLimit : Money.Zero(Balance.Currency);
            if (!allowOverdraft && next < maxDebt)
            {
                throw new DomainException("Debit exceeds wallet credit limit.", "CREDIT_LIMIT_EXCEEDED");
            }
        }
        else if (!allowOverdraft && next.IsNegative)
        {
            throw new DomainException("Insufficient wallet balance.", "INSUFFICIENT_BALANCE");
        }

        Balance = next;
        RaiseDomainEvent(new WalletBalanceChangedDomainEvent(Id, UserId, previous, Balance, reason));
    }

    public void Credit(Money amount, string reason = "Credit")
    {
        EnsureNotArchived();
        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Credit amount must be positive.", "INVALID_CREDIT_AMOUNT");
        }

        var previous = Balance;
        Balance += amount;
        RaiseDomainEvent(new WalletBalanceChangedDomainEvent(Id, UserId, previous, Balance, reason));
    }

    public void AdjustBalance(Money newBalance, string reason = "Manual adjustment", bool allowNegative = false)
    {
        EnsureNotArchived();
        ArgumentNullException.ThrowIfNull(newBalance);
        newBalance.EnsureSameCurrency(Balance);

        if (Type != WalletType.CreditCard && !allowNegative)
        {
            newBalance.EnsureNonNegative();
        }

        var previous = Balance;
        if (previous == newBalance)
        {
            return;
        }

        Balance = newBalance;
        RaiseDomainEvent(new WalletBalanceChangedDomainEvent(Id, UserId, previous, Balance, reason));
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Wallet name is required.", "INVALID_WALLET_NAME");
        }

        Name = name.Trim();
    }

    public void Archive() => IsArchived = true;

    public void Unarchive() => IsArchived = false;

    private void EnsureNotArchived()
    {
        if (IsArchived)
        {
            throw new DomainException("Cannot mutate an archived wallet.", "WALLET_ARCHIVED");
        }
    }
}
