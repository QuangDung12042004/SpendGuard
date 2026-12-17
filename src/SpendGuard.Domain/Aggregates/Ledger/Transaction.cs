// =============================================================================
// File: Transaction.cs
// Mục đích: Định nghĩa Aggregate Root Transaction đại diện cho từng bút toán Thu, Chi hoặc Chuyển khoản nội bộ cùng nguồn nạp, trạng thái và danh sách Tag.
// Tác dụng: Là thực thể trung tâm của sổ cái Ledger trong SpendGuard, đảm bảo tính toàn vẹn nghiệp vụ (chặn sửa giao dịch đã Voided, phát sự kiện TransactionRecorded/Voided).
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Ledger;

public sealed class Transaction : AggregateRoot
{
    private readonly List<TransactionTag> _tags = [];

    public Guid UserId { get; private set; }
    public Guid WalletId { get; private set; }
    public Guid? DestinationWalletId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public TransactionType Type { get; private set; }
    public Money Amount { get; private set; } = Money.Zero();
    public DateTimeOffset OccurredAt { get; private set; }
    public string? MerchantName { get; private set; }
    public string? Description { get; private set; }
    public string? Notes { get; private set; }
    public TransactionSource Source { get; private set; }
    public TransactionStatus Status { get; private set; }
    public string? ExternalReference { get; private set; }
    public Guid? IngestionLogId { get; private set; }
    public Guid? RecurringRuleId { get; private set; }
    public bool IsImpulse { get; private set; }
    public bool NeedsReview { get; private set; }
    public bool IsExcludedFromReport { get; private set; }
    public bool IsOutlier { get; private set; }
    public Guid? LinkedTransactionId { get; private set; }
    public string? MetadataJson { get; private set; }

    public IReadOnlyCollection<TransactionTag> Tags => _tags.AsReadOnly();

    private Transaction()
    {
    }

    private Transaction(
        Guid id,
        Guid userId,
        Guid walletId,
        Guid? destinationWalletId,
        Guid? categoryId,
        TransactionType type,
        Money amount,
        DateTimeOffset occurredAt,
        string? merchantName,
        string? description,
        string? notes,
        TransactionSource source,
        TransactionStatus status,
        string? externalReference,
        Guid? ingestionLogId,
        Guid? recurringRuleId,
        bool isImpulse,
        bool needsReview,
        bool isExcludedFromReport,
        bool isOutlier,
        Guid? linkedTransactionId,
        string? metadataJson) : base(id)
    {
        UserId = userId;
        WalletId = walletId;
        DestinationWalletId = destinationWalletId;
        CategoryId = categoryId;
        Type = type;
        Amount = amount;
        OccurredAt = occurredAt;
        MerchantName = merchantName;
        Description = description;
        Notes = notes;
        Source = source;
        Status = status;
        ExternalReference = externalReference;
        IngestionLogId = ingestionLogId;
        RecurringRuleId = recurringRuleId;
        IsImpulse = isImpulse;
        NeedsReview = needsReview;
        IsExcludedFromReport = isExcludedFromReport;
        IsOutlier = isOutlier;
        LinkedTransactionId = linkedTransactionId;
        MetadataJson = metadataJson;
    }

    public static Transaction RecordExpense(
        Guid userId,
        Guid walletId,
        Money amount,
        DateTimeOffset occurredAt,
        Guid? categoryId = null,
        string? merchantName = null,
        string? description = null,
        string? notes = null,
        TransactionSource source = TransactionSource.Manual,
        string? externalReference = null,
        Guid? ingestionLogId = null,
        Guid? recurringRuleId = null,
        bool isImpulse = false,
        bool needsReview = false,
        bool isExcludedFromReport = false,
        bool isOutlier = false,
        Guid? linkedTransactionId = null,
        string? metadataJson = null)
    {
        return CreateInternal(
            userId,
            walletId,
            destinationWalletId: null,
            categoryId,
            TransactionType.Expense,
            amount,
            occurredAt,
            merchantName,
            description,
            notes,
            source,
            externalReference,
            ingestionLogId,
            recurringRuleId,
            isImpulse,
            needsReview,
            isExcludedFromReport,
            isOutlier,
            linkedTransactionId,
            metadataJson);
    }

    public static Transaction RecordIncome(
        Guid userId,
        Guid walletId,
        Money amount,
        DateTimeOffset occurredAt,
        Guid? categoryId = null,
        string? merchantName = null,
        string? description = null,
        string? notes = null,
        TransactionSource source = TransactionSource.Manual,
        string? externalReference = null,
        Guid? ingestionLogId = null,
        Guid? recurringRuleId = null,
        bool needsReview = false,
        bool isExcludedFromReport = false,
        bool isOutlier = false,
        Guid? linkedTransactionId = null,
        string? metadataJson = null)
    {
        return CreateInternal(
            userId,
            walletId,
            destinationWalletId: null,
            categoryId,
            TransactionType.Income,
            amount,
            occurredAt,
            merchantName,
            description,
            notes,
            source,
            externalReference,
            ingestionLogId,
            recurringRuleId,
            isImpulse: false,
            needsReview,
            isExcludedFromReport,
            isOutlier,
            linkedTransactionId,
            metadataJson);
    }

    public static Transaction RecordTransfer(
        Guid userId,
        Guid sourceWalletId,
        Guid destinationWalletId,
        Money amount,
        DateTimeOffset occurredAt,
        string? description = null,
        string? notes = null,
        TransactionSource source = TransactionSource.Manual,
        string? externalReference = null)
    {
        if (destinationWalletId == Guid.Empty)
        {
            throw new DomainException("Destination wallet is required for a transfer.", "INVALID_DESTINATION_WALLET");
        }

        if (sourceWalletId == destinationWalletId)
        {
            throw new DomainException("Source and destination wallets must be different.", "SAME_WALLET_TRANSFER");
        }

        return CreateInternal(
            userId,
            sourceWalletId,
            destinationWalletId,
            categoryId: null,
            TransactionType.Transfer,
            amount,
            occurredAt,
            merchantName: null,
            description,
            notes,
            source,
            externalReference,
            ingestionLogId: null,
            recurringRuleId: null,
            isImpulse: false,
            needsReview: false,
            isExcludedFromReport: true,
            isOutlier: false,
            linkedTransactionId: null,
            metadataJson: null);
    }

    public void Categorize(Guid? categoryId)
    {
        EnsureNotVoided();
        CategoryId = categoryId;
    }

    public void UpdateDetails(string? merchantName, string? description, string? notes, DateTimeOffset? occurredAt = null)
    {
        EnsureNotVoided();
        MerchantName = merchantName?.Trim();
        Description = description?.Trim();
        Notes = notes?.Trim();
        if (occurredAt.HasValue)
        {
            OccurredAt = occurredAt.Value;
        }
    }

    public void AddTag(Guid tagId, DateTimeOffset? taggedAt = null)
    {
        EnsureNotVoided();
        if (_tags.Any(t => t.TagId == tagId))
        {
            return;
        }

        _tags.Add(TransactionTag.Create(Id, tagId, taggedAt));
    }

    public void RemoveTag(Guid tagId)
    {
        EnsureNotVoided();
        var existing = _tags.FirstOrDefault(t => t.TagId == tagId);
        if (existing is not null)
        {
            _tags.Remove(existing);
        }
    }

    public void MarkAsImpulse()
    {
        EnsureNotVoided();
        IsImpulse = true;
    }

    public void ClearImpulseFlag()
    {
        EnsureNotVoided();
        IsImpulse = false;
    }

    public void MarkCleared()
    {
        EnsureNotVoided();
        Status = TransactionStatus.Cleared;
    }

    public void MarkReconciled()
    {
        EnsureNotVoided();
        Status = TransactionStatus.Reconciled;
    }

    public void MarkReviewed(Guid? categoryId = null, bool? isOutlier = null)
    {
        EnsureNotVoided();
        if (categoryId.HasValue)
        {
            CategoryId = categoryId.Value;
        }

        if (isOutlier.HasValue)
        {
            IsOutlier = isOutlier.Value;
        }

        NeedsReview = false;
    }

    public void SetExcludedFromReport(bool isExcluded)
    {
        EnsureNotVoided();
        IsExcludedFromReport = isExcluded;
    }

    public void SetOutlier(bool isOutlier)
    {
        EnsureNotVoided();
        IsOutlier = isOutlier;
    }

    public void LinkToTransaction(Guid linkedTransactionId, bool excludeFromReport = true)
    {
        EnsureNotVoided();
        if (linkedTransactionId == Guid.Empty || linkedTransactionId == Id)
        {
            throw new DomainException("LinkedTransactionId must reference another transaction.", "INVALID_LINKED_TRANSACTION");
        }

        LinkedTransactionId = linkedTransactionId;
        if (excludeFromReport)
        {
            IsExcludedFromReport = true;
        }
    }

    public void Void(string? reason = null)
    {
        if (Status == TransactionStatus.Voided)
        {
            throw new DomainException("Transaction is already voided.", "TRANSACTION_ALREADY_VOIDED");
        }

        Status = TransactionStatus.Voided;
        IsExcludedFromReport = true;
        NeedsReview = false;
        RaiseDomainEvent(new TransactionVoidedDomainEvent(Id, UserId, WalletId, Amount, reason));
    }

    private static Transaction CreateInternal(
        Guid userId,
        Guid walletId,
        Guid? destinationWalletId,
        Guid? categoryId,
        TransactionType type,
        Money amount,
        DateTimeOffset occurredAt,
        string? merchantName,
        string? description,
        string? notes,
        TransactionSource source,
        string? externalReference,
        Guid? ingestionLogId,
        Guid? recurringRuleId,
        bool isImpulse,
        bool needsReview,
        bool isExcludedFromReport,
        bool isOutlier,
        Guid? linkedTransactionId,
        string? metadataJson)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (walletId == Guid.Empty)
        {
            throw new DomainException("WalletId is required.", "INVALID_WALLET_ID");
        }

        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Transaction amount must be greater than zero.", "INVALID_TRANSACTION_AMOUNT");
        }

        var tx = new Transaction(
            Guid.CreateVersion7(),
            userId,
            walletId,
            destinationWalletId,
            categoryId,
            type,
            amount,
            occurredAt,
            merchantName?.Trim(),
            description?.Trim(),
            notes?.Trim(),
            source,
            TransactionStatus.Cleared,
            externalReference?.Trim(),
            ingestionLogId,
            recurringRuleId,
            isImpulse,
            needsReview,
            isExcludedFromReport,
            isOutlier,
            linkedTransactionId,
            metadataJson);

        tx.RaiseDomainEvent(new TransactionRecordedDomainEvent(
            tx.Id,
            tx.UserId,
            tx.WalletId,
            tx.CategoryId,
            tx.Type,
            tx.Amount,
            tx.OccurredAt));

        return tx;
    }

    private void EnsureNotVoided()
    {
        if (Status == TransactionStatus.Voided)
        {
            throw new DomainException("Cannot modify a voided transaction.", "TRANSACTION_VOIDED");
        }
    }
}
