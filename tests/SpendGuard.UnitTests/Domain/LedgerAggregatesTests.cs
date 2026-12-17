// =============================================================================
// File: LedgerAggregatesTests.cs
// Mục đích: Unit test cho các aggregate thuộc nhóm Ledger (Wallet, Transaction, Category).
// Tác dụng: Kiểm chứng cộng/trừ số dư ví, chặn thấu chi, hạn mức thẻ tín dụng và WalletBalanceChangedDomainEvent.
// =============================================================================

using SpendGuard.Domain.Aggregates.Ledger;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;
using Xunit;

namespace SpendGuard.UnitTests.Domain;

public class LedgerAggregatesTests
{
    [Fact]
    public void Wallet_DebitAndCredit_UpdatesBalanceAndEnforcesOverdraft()
    {
        var wallet = Wallet.Create(Guid.NewGuid(), "Main Bank", WalletType.BankAccount, Money.Create(1_000_000m));
        wallet.ClearDomainEvents();

        wallet.Debit(Money.Create(250_000m), "Coffee");
        Assert.Equal(Money.Create(750_000m), wallet.Balance);
        Assert.IsType<WalletBalanceChangedDomainEvent>(Assert.Single(wallet.DomainEvents));

        var ex = Assert.Throws<DomainException>(() => wallet.Debit(Money.Create(800_000m), "Overspend"));
        Assert.Equal("INSUFFICIENT_BALANCE", ex.Code);
    }

    [Fact]
    public void Wallet_CreditCard_AllowsDebitUpToCreditLimit()
    {
        var card = Wallet.Create(
            Guid.NewGuid(),
            "Visa",
            WalletType.CreditCard,
            Money.Zero("VND"),
            creditLimit: Money.Create(5_000_000m));

        card.Debit(Money.Create(4_000_000m));
        Assert.Equal(Money.Create(-4_000_000m), card.Balance);

        var ex = Assert.Throws<DomainException>(() => card.Debit(Money.Create(1_500_000m)));
        Assert.Equal("CREDIT_LIMIT_EXCEEDED", ex.Code);
    }

    [Fact]
    public void Category_ChangeParentToSelf_ThrowsDomainException()
    {
        var category = Category.CreateCustom(Guid.NewGuid(), "Dining", CategoryType.Expense);

        var ex = Assert.Throws<DomainException>(() => category.ChangeParent(category.Id));
        Assert.Equal("SELF_PARENT_CATEGORY", ex.Code);
    }

    [Fact]
    public void Transaction_RecordExpenseTagsAndVoid_RaisesEvents()
    {
        var userId = Guid.NewGuid();
        var walletId = Guid.NewGuid();
        var tagId = Guid.NewGuid();

        var tx = Transaction.RecordExpense(
            userId,
            walletId,
            Money.Create(85_000m),
            DateTimeOffset.UtcNow,
            merchantName: "Highlands Coffee");

        Assert.IsType<TransactionRecordedDomainEvent>(Assert.Single(tx.DomainEvents));
        tx.ClearDomainEvents();

        tx.AddTag(tagId);
        tx.AddTag(tagId); // idempotent
        Assert.Single(tx.Tags);

        tx.Void("Duplicate entry");
        Assert.Equal(TransactionStatus.Voided, tx.Status);
        Assert.IsType<TransactionVoidedDomainEvent>(Assert.Single(tx.DomainEvents));

        Assert.Throws<DomainException>(() => tx.Categorize(Guid.NewGuid()));
    }

    [Fact]
    public void Transaction_TransferToSameWallet_ThrowsDomainException()
    {
        var walletId = Guid.NewGuid();
        var ex = Assert.Throws<DomainException>(() =>
            Transaction.RecordTransfer(Guid.NewGuid(), walletId, walletId, Money.Create(100_000m), DateTimeOffset.UtcNow));

        Assert.Equal("SAME_WALLET_TRANSFER", ex.Code);
    }
}
