// =============================================================================
// File: IngestionAggregatesTests.cs
// Mục đích: Unit test cho các aggregate thuộc nhóm Ingestion (IngestionLog, ParserTemplate).
// Tác dụng: Kiểm chứng vòng đời chuyển trạng thái nạp dữ liệu thô (Received -> Parsed/Failed) và domain events.
// =============================================================================

using SpendGuard.Domain.Aggregates.Ingestion;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using Xunit;

namespace SpendGuard.UnitTests.Domain;

public class IngestionAggregatesTests
{
    [Fact]
    public void IngestionLog_LifecycleTransitions_RaiseExpectedEvents()
    {
        var log = IngestionLog.Receive(
            Guid.NewGuid(),
            IngestionChannel.Sms,
            "Vietcombank",
            "TK 001... -150,000 VND",
            "sha256-abc");

        Assert.Equal(IngestionStatus.Received, log.Status);

        var txId = Guid.NewGuid();
        var templateId = Guid.NewGuid();
        log.MarkParsed(templateId, txId, 0.95m, DateTimeOffset.UtcNow);

        Assert.Equal(IngestionStatus.Parsed, log.Status);
        Assert.Equal(txId, log.CreatedTransactionId);
        Assert.IsType<IngestionParsedDomainEvent>(Assert.Single(log.DomainEvents));
        log.ClearDomainEvents();

        log.MarkFailed("Timeout", DateTimeOffset.UtcNow);
        Assert.Equal(IngestionStatus.Failed, log.Status);
        Assert.IsType<IngestionFailedDomainEvent>(Assert.Single(log.DomainEvents));
    }

    [Fact]
    public void CategoryRule_MatchesVariousModes_AndValidatesRegex()
    {
        var containsRule = CategoryRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Grab",
            "grab",
            RuleMatchType.Contains,
            TransactionType.Expense);

        Assert.True(containsRule.Matches("GRAB*TRIP 123", TransactionType.Expense));
        Assert.False(containsRule.Matches("GRAB*TRIP 123", TransactionType.Income));

        var regexRule = CategoryRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Coffee Regex",
            @"^(highlands|starbucks)\b",
            RuleMatchType.Regex);

        Assert.True(regexRule.Matches("Highlands Coffee Q1"));
        Assert.False(regexRule.Matches("Pho 24"));

        Assert.Throws<DomainException>(() =>
            CategoryRule.Create(Guid.NewGuid(), Guid.NewGuid(), "Bad", "[unclosed", RuleMatchType.Regex));
    }

    [Fact]
    public void ParserTemplate_MatchesSenderAndIncrementsVersionOnUpdate()
    {
        var template = ParserTemplate.Create(
            "VCB SMS",
            "Vietcombank",
            IngestionChannel.Sms,
            @"^Vietcombank$",
            @"-(?<amount>[\d,]+)\s*VND");

        Assert.Equal(1, template.Version);
        Assert.True(template.MatchesSender("vietcombank"));
        Assert.False(template.MatchesSender("Techcombank"));

        template.UpdatePattern(@"^(Vietcombank|VCB)$", @"-(?<amount>[\d,]+)", 50);
        Assert.Equal(2, template.Version);
        Assert.True(template.MatchesSender("VCB"));
    }
}
