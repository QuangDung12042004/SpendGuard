// =============================================================================
// File: TransactionTag.cs
// Mục đích: Định nghĩa Entity liên kết TransactionTag nối giữa Transaction và Tag kèm thời điểm gắn nhãn (TaggedAt).
// Tác dụng: Thực hiện quan hệ nhiều-nhiều trong Bounded Context Ledger của SpendGuard, chỉ cho phép khởi tạo nội bộ thông qua Aggregate Root Transaction.
// =============================================================================

using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.Aggregates.Ledger;

public sealed class TransactionTag : Entity
{
    public Guid TransactionId { get; private set; }
    public Guid TagId { get; private set; }
    public DateTimeOffset TaggedAt { get; private set; }

    private TransactionTag()
    {
    }

    private TransactionTag(Guid id, Guid transactionId, Guid tagId, DateTimeOffset taggedAt)
        : base(id)
    {
        TransactionId = transactionId;
        TagId = tagId;
        TaggedAt = taggedAt;
    }

    internal static TransactionTag Create(Guid transactionId, Guid tagId, DateTimeOffset? taggedAt = null)
    {
        if (transactionId == Guid.Empty)
        {
            throw new DomainException("TransactionId is required.", "INVALID_TRANSACTION_ID");
        }

        if (tagId == Guid.Empty)
        {
            throw new DomainException("TagId is required.", "INVALID_TAG_ID");
        }

        return new TransactionTag(Guid.CreateVersion7(), transactionId, tagId, taggedAt ?? DateTimeOffset.UtcNow);
    }
}
