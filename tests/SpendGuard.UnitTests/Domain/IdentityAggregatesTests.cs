// =============================================================================
// File: IdentityAggregatesTests.cs
// Mục đích: Unit test cho các aggregate thuộc nhóm Identity (User, BudgetProfile).
// Tác dụng: Kiểm chứng chuẩn hóa email, soft-delete/restore idempotent và UserRegisteredDomainEvent.
// =============================================================================

using SpendGuard.Domain.Aggregates.Identity;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;
using Xunit;

namespace SpendGuard.UnitTests.Domain;

public class IdentityAggregatesTests
{
    [Fact]
    public void User_Create_NormalizesEmailAndRaisesRegisteredEvent()
    {
        var user = User.Create("  Alice@Example.COM ", "Alice", "hash123", "vnd");

        Assert.Equal("alice@example.com", user.Email);
        Assert.Equal("Alice", user.DisplayName);
        Assert.Equal("VND", user.DefaultCurrency);
        Assert.True(user.IsActive);

        var evt = Assert.Single(user.DomainEvents);
        var registered = Assert.IsType<UserRegisteredDomainEvent>(evt);
        Assert.Equal(user.Id, registered.UserId);
        Assert.Equal("alice@example.com", registered.Email);
    }

    [Fact]
    public void User_SoftDeleteAndRestore_UpdatesStateIdempotently()
    {
        var user = User.Create("bob@example.com", "Bob", "hash");
        var now = DateTimeOffset.UtcNow;

        user.SoftDelete(now, "admin");
        Assert.True(user.IsDeleted);
        Assert.Equal(now, user.DeletedAt);
        Assert.Equal("admin", user.DeletedBy);

        user.Restore();
        Assert.False(user.IsDeleted);
        Assert.Null(user.DeletedAt);
        Assert.Null(user.DeletedBy);
    }

    [Fact]
    public void BudgetProfile_Create_ComputesSafeDailyLimitAndImpulseThreshold()
    {
        var userId = Guid.NewGuid();
        var profile = BudgetProfile.Create(
            userId,
            Money.Create(30_000_000m, "VND"),
            savingsTargetRatio: 0.25m,
            strictnessLevel: BudgetStrictnessLevel.Strict,
            preferredRoastTone: RoastTone.Sarcastic);

        // 30,000,000 * 0.75 / 30 = 750,000
        Assert.Equal(Money.Create(750_000m, "VND"), profile.SafeDailySpendLimit);
        // 750,000 * 1.5 = 1,125,000
        Assert.Equal(Money.Create(1_125_000m, "VND"), profile.ImpulseThreshold);
        Assert.True(profile.RequiresImpulseCheck(Money.Create(1_200_000m, "VND")));
        Assert.False(profile.RequiresImpulseCheck(Money.Create(500_000m, "VND")));
        Assert.IsType<BudgetProfileUpdatedDomainEvent>(Assert.Single(profile.DomainEvents));
    }

    [Fact]
    public void BudgetProfile_InvalidRatio_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            BudgetProfile.Create(Guid.NewGuid(), Money.Create(10_000_000m), savingsTargetRatio: 1.5m));
    }
}
