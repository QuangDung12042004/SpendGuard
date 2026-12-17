// =============================================================================
// File: UserRoastHistory.cs
// Mục đích: Định nghĩa Aggregate Root UserRoastHistory lưu trữ lịch sử các câu thoại phản hồi/cà khịa đã gửi cho người dùng kèm trạng thái đọc và phản hồi.
// Tác dụng: Hỗ trợ Contextual Roast Engine (0đ phí API) truy vết câu thoại đã dùng để áp dụng luật Cooldown 14 ngày chống lặp nội dung và điều chỉnh mức độ cà khịa theo RoastFeedback.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.Aggregates.Behavioral;

public sealed class UserRoastHistory : AggregateRoot
{
    public Guid UserId { get; private set; }
    public RoastTriggerType TriggerType { get; private set; }
    public RoastTone Tone { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public string? TemplateKey { get; private set; }
    public string? OpenerId { get; private set; }
    public string? EvidenceId { get; private set; }
    public string? CloserId { get; private set; }
    public Guid? RelatedTransactionId { get; private set; }
    public Guid? RelatedBudgetId { get; private set; }
    public Guid? RelatedImpulseCheckId { get; private set; }
    public DateTimeOffset DeliveredAt { get; private set; }
    public bool IsRead { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }
    public RoastFeedback Feedback { get; private set; }

    private UserRoastHistory()
    {
    }

    private UserRoastHistory(
        Guid id,
        Guid userId,
        RoastTriggerType triggerType,
        RoastTone tone,
        string message,
        string? templateKey,
        string? openerId,
        string? evidenceId,
        string? closerId,
        Guid? relatedTransactionId,
        Guid? relatedBudgetId,
        Guid? relatedImpulseCheckId,
        DateTimeOffset deliveredAt) : base(id)
    {
        UserId = userId;
        TriggerType = triggerType;
        Tone = tone;
        Message = message;
        TemplateKey = templateKey;
        OpenerId = openerId;
        EvidenceId = evidenceId;
        CloserId = closerId;
        RelatedTransactionId = relatedTransactionId;
        RelatedBudgetId = relatedBudgetId;
        RelatedImpulseCheckId = relatedImpulseCheckId;
        DeliveredAt = deliveredAt;
        IsRead = false;
        Feedback = RoastFeedback.None;
    }

    public static UserRoastHistory Create(
        Guid userId,
        RoastTriggerType triggerType,
        RoastTone tone,
        string message,
        Guid? relatedTransactionId = null,
        Guid? relatedBudgetId = null,
        Guid? relatedImpulseCheckId = null,
        DateTimeOffset? deliveredAt = null,
        string? templateKey = null,
        string? openerId = null,
        string? evidenceId = null,
        string? closerId = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new DomainException("Roast message is required.", "INVALID_ROAST_MESSAGE");
        }

        var roast = new UserRoastHistory(
            Guid.CreateVersion7(),
            userId,
            triggerType,
            tone,
            message.Trim(),
            templateKey?.Trim(),
            openerId?.Trim(),
            evidenceId?.Trim(),
            closerId?.Trim(),
            relatedTransactionId,
            relatedBudgetId,
            relatedImpulseCheckId,
            deliveredAt ?? DateTimeOffset.UtcNow);

        roast.RaiseDomainEvent(new UserRoastedDomainEvent(
            roast.Id,
            roast.UserId,
            roast.TriggerType,
            roast.Tone,
            roast.RelatedTransactionId));

        return roast;
    }

    public void MarkAsRead(DateTimeOffset readAt)
    {
        if (IsRead)
        {
            return;
        }

        IsRead = true;
        ReadAt = readAt;
    }

    public void SubmitFeedback(RoastFeedback feedback)
    {
        Feedback = feedback;
    }
}
