// =============================================================================
// File: BehavioralAggregatesTests.cs
// Mục đích: Unit test cho các aggregate thuộc nhóm Behavioral (ImpulseCheck, UserRoastHistory).
// Tác dụng: Kiểm chứng logic "Khiên chặn chốt đơn" (cooling-off, gia hạn, quyết định) và domain events.
// =============================================================================

using SpendGuard.Domain.Aggregates.Behavioral;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;
using Xunit;

namespace SpendGuard.UnitTests.Domain;

public class BehavioralAggregatesTests
{
    [Fact]
    public void ImpulseCheck_CreateResistAndExtend_WorksCorrectly()
    {
        var now = new DateTimeOffset(2026, 5, 1, 10, 0, 0, TimeSpan.Zero);
        var check = ImpulseCheck.Create(
            Guid.NewGuid(),
            "Mechanical Keyboard",
            Money.Create(2_500_000m),
            coolingOffHours: 24,
            requestedAt: now);

        Assert.True(check.IsCoolingOffActive(now.AddHours(12)));
        Assert.False(check.IsCoolingOffActive(now.AddHours(25)));
        Assert.IsType<ImpulseCheckCreatedDomainEvent>(Assert.Single(check.DomainEvents));
        check.ClearDomainEvents();

        check.ExtendCoolingOff(TimeSpan.FromHours(12));
        Assert.Equal(now.AddHours(36), check.CoolingOffUntil);

        check.MarkResisted(now.AddHours(30), "Don't need another keyboard");
        Assert.Equal(ImpulseDecision.Resisted, check.Decision);
        Assert.Equal(Money.Create(2_500_000m), check.MoneySaved);
        Assert.IsType<ImpulseCheckResolvedDomainEvent>(Assert.Single(check.DomainEvents));

        var ex = Assert.Throws<DomainException>(() => check.MarkPurchased(now.AddHours(31)));
        Assert.Equal("IMPULSE_CHECK_RESOLVED", ex.Code);
    }

    [Fact]
    public void UserRoastHistory_CreateReadAndFeedback_WorksCorrectly()
    {
        var roast = UserRoastHistory.Create(
            Guid.NewGuid(),
            RoastTriggerType.LateNightSpending,
            RoastTone.Brutal,
            "2 AM milk tea again? Your savings goal is crying.");

        Assert.False(roast.IsRead);
        Assert.IsType<UserRoastedDomainEvent>(Assert.Single(roast.DomainEvents));

        var readAt = DateTimeOffset.UtcNow;
        roast.MarkAsRead(readAt);
        roast.SubmitFeedback(RoastFeedback.Funny);

        Assert.True(roast.IsRead);
        Assert.Equal(readAt, roast.ReadAt);
        Assert.Equal(RoastFeedback.Funny, roast.Feedback);
    }
}
