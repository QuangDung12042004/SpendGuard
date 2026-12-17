// =============================================================================
// File: CategoryBudget.cs
// Mục đích: Định nghĩa Aggregate Root CategoryBudget quản lý hạn mức chi tiêu theo danh mục, theo dõi ngưỡng cảnh báo và đường cơ sở EMA (Exponential Moving Average).
// Tác dụng: Thực thi cơ chế tự học hạn mức danh mục bằng EMA (alpha = 0.3) theo từng chu kỳ và phát sự kiện cảnh báo khi vượt ngưỡng (Warning/Exceeded) trong SpendGuard.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Planning;

public sealed class CategoryBudget : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public BudgetPeriod Period { get; private set; }
    public DateOnly PeriodStart { get; private set; }
    public DateOnly PeriodEnd { get; private set; }
    public Money LimitAmount { get; private set; } = Money.Zero();
    public Money SpentAmount { get; private set; } = Money.Zero();
    public decimal WarningThresholdRatio { get; private set; }
    public BudgetAlertLevel LastAlertLevel { get; private set; }

    // Exponential Moving Average (EMA) baseline tracking
    public Money EmaBaseline { get; private set; } = Money.Zero();
    public decimal EmaAlpha { get; private set; }
    public int EmaSampleCount { get; private set; }
    public bool AutoAdjustLimitFromEma { get; private set; }

    public Money RemainingAmount => LimitAmount - SpentAmount;
    public decimal UtilizationRatio => LimitAmount.IsPositive ? SpentAmount.Amount / LimitAmount.Amount : 0m;
    public bool IsExceeded => SpentAmount > LimitAmount;

    private CategoryBudget()
    {
    }

    private CategoryBudget(
        Guid id,
        Guid userId,
        Guid categoryId,
        BudgetPeriod period,
        DateOnly periodStart,
        DateOnly periodEnd,
        Money limitAmount,
        decimal warningThresholdRatio,
        Money emaBaseline,
        decimal emaAlpha,
        bool autoAdjustLimitFromEma) : base(id)
    {
        UserId = userId;
        CategoryId = categoryId;
        Period = period;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        LimitAmount = limitAmount;
        SpentAmount = Money.Zero(limitAmount.Currency);
        WarningThresholdRatio = warningThresholdRatio;
        LastAlertLevel = BudgetAlertLevel.None;
        EmaBaseline = emaBaseline;
        EmaAlpha = emaAlpha;
        EmaSampleCount = 0;
        AutoAdjustLimitFromEma = autoAdjustLimitFromEma;
    }

    public static CategoryBudget Create(
        Guid userId,
        Guid categoryId,
        BudgetPeriod period,
        DateOnly periodStart,
        DateOnly periodEnd,
        Money limitAmount,
        decimal warningThresholdRatio = 0.80m,
        decimal emaAlpha = 0.30m,
        Money? initialEmaBaseline = null,
        bool autoAdjustLimitFromEma = false)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (categoryId == Guid.Empty)
        {
            throw new DomainException("CategoryId is required.", "INVALID_CATEGORY_ID");
        }

        ValidatePeriodRange(periodStart, periodEnd);
        ArgumentNullException.ThrowIfNull(limitAmount);
        if (!limitAmount.IsPositive)
        {
            throw new DomainException("Budget limit must be greater than zero.", "INVALID_BUDGET_LIMIT");
        }

        ValidateRatio(warningThresholdRatio, "WarningThresholdRatio", "INVALID_WARNING_RATIO");
        ValidateRatio(emaAlpha, "EmaAlpha", "INVALID_EMA_ALPHA");

        var baseline = initialEmaBaseline ?? Money.Zero(limitAmount.Currency);
        baseline.EnsureSameCurrency(limitAmount);
        baseline.EnsureNonNegative();

        return new CategoryBudget(
            Guid.CreateVersion7(),
            userId,
            categoryId,
            period,
            periodStart,
            periodEnd,
            limitAmount,
            warningThresholdRatio,
            baseline,
            emaAlpha,
            autoAdjustLimitFromEma);
    }

    public void RecordSpending(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Spending amount must be positive.", "INVALID_SPENDING_AMOUNT");
        }

        SpentAmount += amount;
        var currentLevel = EvaluateAlertLevel();

        if (currentLevel > LastAlertLevel)
        {
            LastAlertLevel = currentLevel;
            RaiseDomainEvent(new CategoryBudgetThresholdReachedDomainEvent(
                Id,
                UserId,
                CategoryId,
                currentLevel,
                SpentAmount,
                LimitAmount,
                Math.Round(UtilizationRatio, 4, MidpointRounding.AwayFromZero)));
        }
    }

    public void RevertSpending(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Revert amount must be positive.", "INVALID_SPENDING_AMOUNT");
        }

        var next = SpentAmount - amount;
        SpentAmount = next.IsNegative ? Money.Zero(LimitAmount.Currency) : next;
        LastAlertLevel = EvaluateAlertLevel();
    }

    public void UpdateEmaWithPeriodActual(Money periodActual)
    {
        ArgumentNullException.ThrowIfNull(periodActual);
        periodActual.EnsureSameCurrency(LimitAmount);
        periodActual.EnsureNonNegative();

        var previousEma = EmaBaseline;
        var newEma = EmaSampleCount == 0 && EmaBaseline.IsZero
            ? periodActual
            : Money.Create(
                Math.Round(
                    EmaAlpha * periodActual.Amount + (1m - EmaAlpha) * EmaBaseline.Amount,
                    2,
                    MidpointRounding.AwayFromZero),
                LimitAmount.Currency);

        EmaBaseline = newEma;
        EmaSampleCount++;

        RaiseDomainEvent(new CategoryBudgetEmaUpdatedDomainEvent(
            Id,
            UserId,
            CategoryId,
            previousEma,
            newEma,
            EmaAlpha));
    }

    public void ClosePeriodAndRollover(DateOnly nextPeriodStart, DateOnly nextPeriodEnd)
    {
        ValidatePeriodRange(nextPeriodStart, nextPeriodEnd);
        UpdateEmaWithPeriodActual(SpentAmount);

        if (AutoAdjustLimitFromEma && EmaBaseline.IsPositive)
        {
            LimitAmount = EmaBaseline;
        }

        PeriodStart = nextPeriodStart;
        PeriodEnd = nextPeriodEnd;
        SpentAmount = Money.Zero(LimitAmount.Currency);
        LastAlertLevel = BudgetAlertLevel.None;
    }

    public void UpdateLimit(Money newLimit, decimal? warningThresholdRatio = null)
    {
        ArgumentNullException.ThrowIfNull(newLimit);
        newLimit.EnsureSameCurrency(LimitAmount);
        if (!newLimit.IsPositive)
        {
            throw new DomainException("Budget limit must be greater than zero.", "INVALID_BUDGET_LIMIT");
        }

        if (warningThresholdRatio.HasValue)
        {
            ValidateRatio(warningThresholdRatio.Value, "WarningThresholdRatio", "INVALID_WARNING_RATIO");
            WarningThresholdRatio = warningThresholdRatio.Value;
        }

        LimitAmount = newLimit;
        LastAlertLevel = EvaluateAlertLevel();
    }

    private BudgetAlertLevel EvaluateAlertLevel()
    {
        if (SpentAmount > LimitAmount)
        {
            return BudgetAlertLevel.Exceeded;
        }

        if (UtilizationRatio >= WarningThresholdRatio)
        {
            return BudgetAlertLevel.Warning;
        }

        return BudgetAlertLevel.None;
    }

    private static void ValidatePeriodRange(DateOnly start, DateOnly end)
    {
        if (end < start)
        {
            throw new DomainException("PeriodEnd cannot be earlier than PeriodStart.", "INVALID_BUDGET_PERIOD");
        }
    }

    private static void ValidateRatio(decimal ratio, string fieldName, string code)
    {
        if (ratio is <= 0m or > 1m)
        {
            throw new DomainException($"{fieldName} must be in (0, 1].", code);
        }
    }
}
