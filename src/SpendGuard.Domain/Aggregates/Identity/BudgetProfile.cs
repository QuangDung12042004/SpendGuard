// =============================================================================
// File: BudgetProfile.cs
// Mục đích: Định nghĩa Aggregate Root BudgetProfile lưu mục tiêu thu nhập, tỷ lệ tiết kiệm, hạn mức chi tiêu ngày, ngày chốt lương và cấu hình Roast/Cooling-off.
// Tác dụng: Cung cấp tham số cốt lõi cho Engine cá nhân hóa 3 lớp của SpendGuard (tính Daily Safe-to-Spend, ngưỡng kích hoạt Khiên chặn chốt đơn và tông giọng Contextual Roast Engine).
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Identity;

public sealed class BudgetProfile : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Money MonthlyIncomeTarget { get; private set; } = Money.Zero();
    public Money FixedExpensesTotal { get; private set; } = Money.Zero();
    public Money HourlyWage { get; private set; } = Money.Zero();
    public Money SafeDailySpendLimit { get; private set; } = Money.Zero();
    public decimal SavingsTargetRatio { get; private set; }
    public Money ImpulseThreshold { get; private set; } = Money.Zero();
    public decimal WeekdayWeight { get; private set; } = 1.00m;
    public decimal WeekendWeight { get; private set; } = 1.50m;
    public int DefaultCoolingOffHours { get; private set; }
    public int PaydayDayOfMonth { get; private set; }
    public PayCycle PayCycle { get; private set; }
    public BudgetStrictnessLevel StrictnessLevel { get; private set; }
    public RoastTone PreferredRoastTone { get; private set; }
    public bool EnableAutoRoast { get; private set; }
    public int DailyRoastCap { get; private set; } = 3;
    public string? MetadataJson { get; private set; }

    private BudgetProfile()
    {
    }

    private BudgetProfile(
        Guid id,
        Guid userId,
        Money monthlyIncomeTarget,
        Money fixedExpensesTotal,
        Money hourlyWage,
        Money safeDailySpendLimit,
        decimal savingsTargetRatio,
        Money impulseThreshold,
        decimal weekdayWeight,
        decimal weekendWeight,
        int defaultCoolingOffHours,
        int paydayDayOfMonth,
        PayCycle payCycle,
        BudgetStrictnessLevel strictnessLevel,
        RoastTone preferredRoastTone,
        bool enableAutoRoast,
        int dailyRoastCap) : base(id)
    {
        UserId = userId;
        MonthlyIncomeTarget = monthlyIncomeTarget;
        FixedExpensesTotal = fixedExpensesTotal;
        HourlyWage = hourlyWage;
        SafeDailySpendLimit = safeDailySpendLimit;
        SavingsTargetRatio = savingsTargetRatio;
        ImpulseThreshold = impulseThreshold;
        WeekdayWeight = weekdayWeight;
        WeekendWeight = weekendWeight;
        DefaultCoolingOffHours = defaultCoolingOffHours;
        PaydayDayOfMonth = paydayDayOfMonth;
        PayCycle = payCycle;
        StrictnessLevel = strictnessLevel;
        PreferredRoastTone = preferredRoastTone;
        EnableAutoRoast = enableAutoRoast;
        DailyRoastCap = dailyRoastCap;
    }

    public static BudgetProfile Create(
        Guid userId,
        Money monthlyIncomeTarget,
        decimal savingsTargetRatio = 0.20m,
        Money? safeDailySpendLimit = null,
        Money? impulseThreshold = null,
        int defaultCoolingOffHours = 24,
        int paydayDayOfMonth = 1,
        PayCycle payCycle = PayCycle.Monthly,
        BudgetStrictnessLevel strictnessLevel = BudgetStrictnessLevel.Balanced,
        RoastTone preferredRoastTone = RoastTone.Witty,
        bool enableAutoRoast = true,
        Money? fixedExpensesTotal = null,
        Money? hourlyWage = null,
        decimal weekdayWeight = 1.00m,
        decimal weekendWeight = 1.50m,
        int dailyRoastCap = 3)
    {
        ValidateUserId(userId);
        ArgumentNullException.ThrowIfNull(monthlyIncomeTarget);
        monthlyIncomeTarget.EnsureNonNegative();
        ValidateRatio(savingsTargetRatio);
        ValidateCoolingOffHours(defaultCoolingOffHours);
        ValidatePayday(paydayDayOfMonth);
        ValidateDayWeights(weekdayWeight, weekendWeight);

        var fixedExpenses = fixedExpensesTotal ?? Money.Zero(monthlyIncomeTarget.Currency);
        fixedExpenses.EnsureSameCurrency(monthlyIncomeTarget);
        fixedExpenses.EnsureNonNegative();

        var effectiveWage = hourlyWage
            ?? Money.Create(
                Math.Round(monthlyIncomeTarget.Amount / 176m, 2, MidpointRounding.AwayFromZero),
                monthlyIncomeTarget.Currency);
        effectiveWage.EnsureSameCurrency(monthlyIncomeTarget);
        effectiveWage.EnsureNonNegative();

        var disposable = Math.Max(0m, monthlyIncomeTarget.Amount - fixedExpenses.Amount);
        var computedDaily = safeDailySpendLimit
            ?? Money.Create(
                Math.Round(disposable * (1m - savingsTargetRatio) / 30m, 2, MidpointRounding.AwayFromZero),
                monthlyIncomeTarget.Currency);
        computedDaily.EnsureSameCurrency(monthlyIncomeTarget);
        computedDaily.EnsureNonNegative();

        var computedImpulse = impulseThreshold
            ?? Money.Create(
                Math.Round(computedDaily.Amount * 1.5m, 2, MidpointRounding.AwayFromZero),
                monthlyIncomeTarget.Currency);
        computedImpulse.EnsureSameCurrency(monthlyIncomeTarget);
        computedImpulse.EnsureNonNegative();

        var profile = new BudgetProfile(
            Guid.CreateVersion7(),
            userId,
            monthlyIncomeTarget,
            fixedExpenses,
            effectiveWage,
            computedDaily,
            savingsTargetRatio,
            computedImpulse,
            weekdayWeight,
            weekendWeight,
            defaultCoolingOffHours,
            paydayDayOfMonth,
            payCycle,
            strictnessLevel,
            preferredRoastTone,
            enableAutoRoast,
            Math.Clamp(dailyRoastCap, 0, 10));

        profile.RaiseDomainEvent(new BudgetProfileUpdatedDomainEvent(
            profile.Id,
            profile.UserId,
            profile.MonthlyIncomeTarget,
            profile.StrictnessLevel));

        return profile;
    }

    public void UpdateTargets(
        Money monthlyIncomeTarget,
        decimal savingsTargetRatio,
        Money? safeDailySpendLimit = null,
        Money? impulseThreshold = null,
        int? paydayDayOfMonth = null,
        PayCycle? payCycle = null)
    {
        ArgumentNullException.ThrowIfNull(monthlyIncomeTarget);
        monthlyIncomeTarget.EnsureNonNegative();
        ValidateRatio(savingsTargetRatio);

        var nextDaily = safeDailySpendLimit
            ?? Money.Create(
                Math.Round(monthlyIncomeTarget.Amount * (1m - savingsTargetRatio) / 30m, 2, MidpointRounding.AwayFromZero),
                monthlyIncomeTarget.Currency);
        nextDaily.EnsureSameCurrency(monthlyIncomeTarget);
        nextDaily.EnsureNonNegative();

        var nextImpulse = impulseThreshold ?? ImpulseThreshold;
        nextImpulse.EnsureSameCurrency(monthlyIncomeTarget);
        nextImpulse.EnsureNonNegative();

        if (paydayDayOfMonth.HasValue)
        {
            ValidatePayday(paydayDayOfMonth.Value);
            PaydayDayOfMonth = paydayDayOfMonth.Value;
        }

        if (payCycle.HasValue)
        {
            PayCycle = payCycle.Value;
        }

        MonthlyIncomeTarget = monthlyIncomeTarget;
        SavingsTargetRatio = savingsTargetRatio;
        SafeDailySpendLimit = nextDaily;
        ImpulseThreshold = nextImpulse;

        RaiseDomainEvent(new BudgetProfileUpdatedDomainEvent(
            Id,
            UserId,
            MonthlyIncomeTarget,
            StrictnessLevel));
    }

    public void UpdateBehavioralSettings(
        BudgetStrictnessLevel strictnessLevel,
        RoastTone preferredRoastTone,
        int defaultCoolingOffHours,
        bool enableAutoRoast)
    {
        ValidateCoolingOffHours(defaultCoolingOffHours);

        StrictnessLevel = strictnessLevel;
        PreferredRoastTone = preferredRoastTone;
        DefaultCoolingOffHours = defaultCoolingOffHours;
        EnableAutoRoast = enableAutoRoast;

        RaiseDomainEvent(new BudgetProfileUpdatedDomainEvent(
            Id,
            UserId,
            MonthlyIncomeTarget,
            StrictnessLevel));
    }

    public bool RequiresImpulseCheck(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        amount.EnsureSameCurrency(ImpulseThreshold);
        return amount >= ImpulseThreshold && ImpulseThreshold.IsPositive;
    }

    public Money GetVariableBudget()
    {
        var savingsAmount = Math.Round(MonthlyIncomeTarget.Amount * SavingsTargetRatio, 2, MidpointRounding.AwayFromZero);
        var variable = Math.Max(0m, MonthlyIncomeTarget.Amount - FixedExpensesTotal.Amount - savingsAmount);
        return Money.Create(variable, MonthlyIncomeTarget.Currency);
    }

    public Money GetEffectiveHourlyWage()
    {
        if (HourlyWage.IsPositive)
        {
            return HourlyWage;
        }

        return MonthlyIncomeTarget.IsPositive
            ? Money.Create(Math.Round(MonthlyIncomeTarget.Amount / 176m, 2, MidpointRounding.AwayFromZero), MonthlyIncomeTarget.Currency)
            : Money.Zero(MonthlyIncomeTarget.Currency);
    }

    public void UpdateFixedExpensesAndWage(Money fixedExpensesTotal, Money? hourlyWage = null)
    {
        ArgumentNullException.ThrowIfNull(fixedExpensesTotal);
        fixedExpensesTotal.EnsureSameCurrency(MonthlyIncomeTarget);
        fixedExpensesTotal.EnsureNonNegative();

        FixedExpensesTotal = fixedExpensesTotal;

        if (hourlyWage is not null)
        {
            hourlyWage.EnsureSameCurrency(MonthlyIncomeTarget);
            hourlyWage.EnsureNonNegative();
            HourlyWage = hourlyWage;
        }
    }

    public void UpdateDayWeights(decimal weekdayWeight, decimal weekendWeight)
    {
        ValidateDayWeights(weekdayWeight, weekendWeight);
        WeekdayWeight = Math.Round(weekdayWeight, 2, MidpointRounding.AwayFromZero);
        WeekendWeight = Math.Round(weekendWeight, 2, MidpointRounding.AwayFromZero);
    }

    private static void ValidateDayWeights(decimal weekdayWeight, decimal weekendWeight)
    {
        if (weekdayWeight <= 0m || weekendWeight <= 0m)
        {
            throw new DomainException("Day weights must be greater than zero.", "INVALID_DAY_WEIGHTS");
        }
    }

    private static void ValidateUserId(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }
    }

    private static void ValidateRatio(decimal ratio)
    {
        if (ratio is < 0m or > 1m)
        {
            throw new DomainException("Savings target ratio must be between 0 and 1.", "INVALID_SAVINGS_RATIO");
        }
    }

    private static void ValidateCoolingOffHours(int hours)
    {
        if (hours <= 0)
        {
            throw new DomainException("Cooling-off hours must be greater than zero.", "INVALID_COOLING_OFF_HOURS");
        }
    }

    private static void ValidatePayday(int day)
    {
        if (day is < 1 or > 31)
        {
            throw new DomainException("Payday day of month must be between 1 and 31.", "INVALID_PAYDAY");
        }
    }
}
