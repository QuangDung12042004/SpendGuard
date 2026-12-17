// =============================================================================
// File: ImpulseCheck.cs
// Mục đích: Định nghĩa Aggregate Root ImpulseCheck quản lý phiên kiểm tra chi tiêu bốc đồng và thời gian làm nguội (Cooling-Off mặc định 24h).
// Tác dụng: Thực thi tính năng "Khiên chặn chốt đơn" (Pre-Spend Impulse Shield) trong SpendGuard; nếu người dùng nhịn mua (Resisted), số tiền tiết kiệm được ghi nhận vào Quỹ Nhịn Thành Công.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Behavioral;

public sealed class ImpulseCheck : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string ItemName { get; private set; } = string.Empty;
    public Money EstimatedCost { get; private set; } = Money.Zero();
    public string? TriggerReason { get; private set; }
    public DateTimeOffset RequestedAt { get; private set; }
    public DateTimeOffset CoolingOffUntil { get; private set; }
    public ImpulseDecision Decision { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public Guid? ResultingTransactionId { get; private set; }
    public string? ReflectionNote { get; private set; }
    public decimal? WorkHoursCost { get; private set; }
    public decimal? CurrentDailySafeToSpend { get; private set; }
    public decimal? ProjectedDailySafeToSpend { get; private set; }
    public int? SavingsGoalDelayDays { get; private set; }

    public bool IsCoolingOffActive(DateTimeOffset now) =>
        Decision == ImpulseDecision.Pending && now < CoolingOffUntil;

    public Money MoneySaved =>
        Decision == ImpulseDecision.Resisted ? EstimatedCost : Money.Zero(EstimatedCost.Currency);

    private ImpulseCheck()
    {
    }

    private ImpulseCheck(
        Guid id,
        Guid userId,
        Guid? categoryId,
        string itemName,
        Money estimatedCost,
        string? triggerReason,
        DateTimeOffset requestedAt,
        DateTimeOffset coolingOffUntil,
        decimal? workHoursCost,
        decimal? currentDailySafeToSpend,
        decimal? projectedDailySafeToSpend,
        int? savingsGoalDelayDays) : base(id)
    {
        UserId = userId;
        CategoryId = categoryId;
        ItemName = itemName;
        EstimatedCost = estimatedCost;
        TriggerReason = triggerReason;
        RequestedAt = requestedAt;
        CoolingOffUntil = coolingOffUntil;
        WorkHoursCost = workHoursCost;
        CurrentDailySafeToSpend = currentDailySafeToSpend;
        ProjectedDailySafeToSpend = projectedDailySafeToSpend;
        SavingsGoalDelayDays = savingsGoalDelayDays;
        Decision = ImpulseDecision.Pending;
    }

    public static ImpulseCheck Create(
        Guid userId,
        string itemName,
        Money estimatedCost,
        int coolingOffHours = 24,
        Guid? categoryId = null,
        string? triggerReason = null,
        DateTimeOffset? requestedAt = null,
        decimal? workHoursCost = null,
        decimal? currentDailySafeToSpend = null,
        decimal? projectedDailySafeToSpend = null,
        int? savingsGoalDelayDays = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (string.IsNullOrWhiteSpace(itemName))
        {
            throw new DomainException("Item name is required.", "INVALID_ITEM_NAME");
        }

        ArgumentNullException.ThrowIfNull(estimatedCost);
        if (!estimatedCost.IsPositive)
        {
            throw new DomainException("Estimated cost must be greater than zero.", "INVALID_ESTIMATED_COST");
        }

        if (coolingOffHours <= 0)
        {
            throw new DomainException("Cooling-off hours must be greater than zero.", "INVALID_COOLING_OFF_HOURS");
        }

        var now = requestedAt ?? DateTimeOffset.UtcNow;
        var until = now.AddHours(coolingOffHours);

        var check = new ImpulseCheck(
            Guid.CreateVersion7(),
            userId,
            categoryId,
            itemName.Trim(),
            estimatedCost,
            triggerReason?.Trim(),
            now,
            until,
            workHoursCost,
            currentDailySafeToSpend,
            projectedDailySafeToSpend,
            savingsGoalDelayDays);

        check.RaiseDomainEvent(new ImpulseCheckCreatedDomainEvent(
            check.Id,
            check.UserId,
            check.ItemName,
            check.EstimatedCost,
            check.CoolingOffUntil));

        return check;
    }

    public void MarkResisted(DateTimeOffset resolvedAt, string? reflectionNote = null)
    {
        EnsurePending();
        Decision = ImpulseDecision.Resisted;
        ResolvedAt = resolvedAt;
        ReflectionNote = reflectionNote?.Trim();

        RaiseDomainEvent(new ImpulseCheckResolvedDomainEvent(Id, UserId, Decision, EstimatedCost));
    }

    public void MarkPurchased(DateTimeOffset resolvedAt, Guid? resultingTransactionId = null, string? reflectionNote = null)
    {
        EnsurePending();
        Decision = ImpulseDecision.Purchased;
        ResolvedAt = resolvedAt;
        ResultingTransactionId = resultingTransactionId;
        ReflectionNote = reflectionNote?.Trim();

        RaiseDomainEvent(new ImpulseCheckResolvedDomainEvent(Id, UserId, Decision, EstimatedCost));
    }

    public void MarkExpired(DateTimeOffset resolvedAt)
    {
        EnsurePending();
        Decision = ImpulseDecision.Expired;
        ResolvedAt = resolvedAt;

        RaiseDomainEvent(new ImpulseCheckResolvedDomainEvent(Id, UserId, Decision, EstimatedCost));
    }

    public void ExtendCoolingOff(TimeSpan additionalDuration)
    {
        EnsurePending();
        if (additionalDuration <= TimeSpan.Zero)
        {
            throw new DomainException("Additional cooling-off duration must be positive.", "INVALID_DURATION");
        }

        CoolingOffUntil = CoolingOffUntil.Add(additionalDuration);
    }

    private void EnsurePending()
    {
        if (Decision != ImpulseDecision.Pending)
        {
            throw new DomainException("Impulse check has already been resolved.", "IMPULSE_CHECK_RESOLVED");
        }
    }
}
