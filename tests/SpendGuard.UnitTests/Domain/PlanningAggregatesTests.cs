// =============================================================================
// File: PlanningAggregatesTests.cs
// Mục đích: Unit test cho các aggregate thuộc nhóm Planning (CategoryBudget, SavingsGoal, RecurringRule).
// Tác dụng: Kiểm chứng ngưỡng cảnh báo ngân sách, cơ chế tự điều chỉnh EMA rollover và các sự kiện liên quan.
// =============================================================================

using SpendGuard.Domain.Aggregates.Planning;
using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.ValueObjects;
using Xunit;

namespace SpendGuard.UnitTests.Domain;

public class PlanningAggregatesTests
{
    [Fact]
    public void CategoryBudget_ThresholdsAndEmaRollover_WorkCorrectly()
    {
        var budget = CategoryBudget.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            BudgetPeriod.Monthly,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 1, 31),
            Money.Create(1_000_000m),
            warningThresholdRatio: 0.80m,
            emaAlpha: 0.40m,
            autoAdjustLimitFromEma: true);

        budget.RecordSpending(Money.Create(850_000m));
        Assert.Equal(BudgetAlertLevel.Warning, budget.LastAlertLevel);
        var warnEvt = Assert.IsType<CategoryBudgetThresholdReachedDomainEvent>(Assert.Single(budget.DomainEvents));
        Assert.Equal(BudgetAlertLevel.Warning, warnEvt.AlertLevel);
        budget.ClearDomainEvents();

        budget.RecordSpending(Money.Create(350_000m));
        Assert.Equal(BudgetAlertLevel.Exceeded, budget.LastAlertLevel);
        Assert.True(budget.IsExceeded);
        budget.ClearDomainEvents();

        // Period 1 actual = 1,200,000 => initial EMA = 1,200,000
        budget.ClosePeriodAndRollover(new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));
        Assert.Equal(Money.Create(1_200_000m), budget.EmaBaseline);
        Assert.Equal(Money.Create(1_200_000m), budget.LimitAmount);
        Assert.Equal(Money.Zero("VND"), budget.SpentAmount);
        Assert.Equal(BudgetAlertLevel.None, budget.LastAlertLevel);
        Assert.IsType<CategoryBudgetEmaUpdatedDomainEvent>(Assert.Single(budget.DomainEvents));
        budget.ClearDomainEvents();

        // Period 2 actual = 700,000 => EMA = 0.4 * 700,000 + 0.6 * 1,200,000 = 1,000,000
        budget.RecordSpending(Money.Create(700_000m));
        budget.ClosePeriodAndRollover(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));
        Assert.Equal(Money.Create(1_000_000m), budget.EmaBaseline);
        Assert.Equal(Money.Create(1_000_000m), budget.LimitAmount);
    }

    [Fact]
    public void SavingsGoal_ContributeToCompletionAndWithdraw_TransitionsStatus()
    {
        var goal = SavingsGoal.Create(Guid.NewGuid(), "Emergency Fund", Money.Create(10_000_000m));

        goal.Contribute(Money.Create(4_000_000m));
        Assert.Equal(SavingsGoalStatus.Active, goal.Status);
        Assert.Equal(Money.Create(6_000_000m), goal.RemainingAmount);
        Assert.Single(goal.DomainEvents);
        goal.ClearDomainEvents();

        goal.Contribute(Money.Create(6_000_000m));
        Assert.Equal(SavingsGoalStatus.Completed, goal.Status);
        Assert.NotNull(goal.CompletedAt);
        Assert.Equal(2, goal.DomainEvents.Count); // Progress + Completed

        goal.Withdraw(Money.Create(1_000_000m));
        Assert.Equal(SavingsGoalStatus.Active, goal.Status);
        Assert.Null(goal.CompletedAt);
    }

    [Fact]
    public void RecurringRule_MarkExecuted_AdvancesNextRunAndDeactivatesAfterEndDate()
    {
        var start = new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);
        var end = new DateTimeOffset(2026, 2, 1, 9, 0, 0, TimeSpan.Zero);

        var rule = RecurringRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Internet Bill",
            TransactionType.Expense,
            Money.Create(300_000m),
            RecurrenceFrequency.Monthly,
            start,
            endDate: end);

        Assert.True(rule.IsDue(start));
        rule.MarkExecuted(start);
        Assert.True(rule.IsActive);
        Assert.Equal(new DateTimeOffset(2026, 2, 1, 9, 0, 0, TimeSpan.Zero), rule.NextRunAt);
        Assert.IsType<RecurringRuleExecutedDomainEvent>(Assert.Single(rule.DomainEvents));

        rule.MarkExecuted(end);
        Assert.False(rule.IsActive);
    }
}
