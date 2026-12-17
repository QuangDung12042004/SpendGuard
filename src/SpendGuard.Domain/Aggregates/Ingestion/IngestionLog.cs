// =============================================================================
// File: IngestionLog.cs
// Mục đích: Định nghĩa Aggregate Root IngestionLog ghi vết payload thô, mã băm (PayloadHash), độ tin cậy phân tích và trạng thái xử lý từ các kênh nạp.
// Tác dụng: Đảm bảo khả năng truy vết và chống ghi trùng giao dịch trong Unified Ingestion Pipeline (Notification, iOS Shortcut, Telegram, OCR) của SpendGuard.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.Domain.Aggregates.Ingestion;

public sealed class IngestionLog : AggregateRoot
{
    public Guid UserId { get; private set; }
    public IngestionChannel Channel { get; private set; }
    public string SourceSender { get; private set; } = string.Empty;
    public string RawPayload { get; private set; } = string.Empty;
    public string PayloadHash { get; private set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; private set; }
    public IngestionStatus Status { get; private set; }
    public Guid? MatchedTemplateId { get; private set; }
    public Guid? CreatedTransactionId { get; private set; }
    public decimal? ParseConfidence { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }

    private IngestionLog()
    {
    }

    private IngestionLog(
        Guid id,
        Guid userId,
        IngestionChannel channel,
        string sourceSender,
        string rawPayload,
        string payloadHash,
        DateTimeOffset receivedAt) : base(id)
    {
        UserId = userId;
        Channel = channel;
        SourceSender = sourceSender;
        RawPayload = rawPayload;
        PayloadHash = payloadHash;
        ReceivedAt = receivedAt;
        Status = IngestionStatus.Received;
    }

    public static IngestionLog Receive(
        Guid userId,
        IngestionChannel channel,
        string sourceSender,
        string rawPayload,
        string payloadHash,
        DateTimeOffset? receivedAt = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (string.IsNullOrWhiteSpace(sourceSender))
        {
            throw new DomainException("SourceSender is required.", "INVALID_SOURCE_SENDER");
        }

        if (string.IsNullOrWhiteSpace(rawPayload))
        {
            throw new DomainException("RawPayload is required.", "INVALID_PAYLOAD");
        }

        if (string.IsNullOrWhiteSpace(payloadHash))
        {
            throw new DomainException("PayloadHash is required.", "INVALID_PAYLOAD_HASH");
        }

        return new IngestionLog(
            Guid.CreateVersion7(),
            userId,
            channel,
            sourceSender.Trim(),
            rawPayload,
            payloadHash.Trim(),
            receivedAt ?? DateTimeOffset.UtcNow);
    }

    public void MarkParsed(
        Guid? matchedTemplateId,
        Guid createdTransactionId,
        decimal confidence,
        DateTimeOffset processedAt)
    {
        if (createdTransactionId == Guid.Empty)
        {
            throw new DomainException("CreatedTransactionId is required.", "INVALID_TRANSACTION_ID");
        }

        if (confidence is < 0m or > 1m)
        {
            throw new DomainException("Parse confidence must be between 0 and 1.", "INVALID_CONFIDENCE");
        }

        Status = IngestionStatus.Parsed;
        MatchedTemplateId = matchedTemplateId;
        CreatedTransactionId = createdTransactionId;
        ParseConfidence = confidence;
        ErrorMessage = null;
        ProcessedAt = processedAt;

        RaiseDomainEvent(new IngestionParsedDomainEvent(Id, UserId, matchedTemplateId, createdTransactionId));
    }

    public void MarkDuplicate(DateTimeOffset processedAt)
    {
        Status = IngestionStatus.Duplicate;
        ProcessedAt = processedAt;
    }

    public void MarkRequiresReview(string reason, decimal? confidence, DateTimeOffset processedAt)
    {
        if (confidence is < 0m or > 1m)
        {
            throw new DomainException("Parse confidence must be between 0 and 1.", "INVALID_CONFIDENCE");
        }

        Status = IngestionStatus.RequiresReview;
        ParseConfidence = confidence;
        ErrorMessage = reason?.Trim();
        ProcessedAt = processedAt;
    }

    public void MarkFailed(string errorMessage, DateTimeOffset processedAt)
    {
        var message = string.IsNullOrWhiteSpace(errorMessage) ? "Unknown ingestion error." : errorMessage.Trim();
        Status = IngestionStatus.Failed;
        ErrorMessage = message;
        ProcessedAt = processedAt;

        RaiseDomainEvent(new IngestionFailedDomainEvent(Id, UserId, Channel, message));
    }
}
