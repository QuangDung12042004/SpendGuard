// =============================================================================
// File: SavingsGoal.cs
// Mục đích: Định nghĩa Aggregate Root SavingsGoal quản lý hũ/mục tiêu tiết kiệm, tiến độ đóng góp (Contribute/Withdraw) và trạng thái hoàn thành.
// Tác dụng: Đóng vai trò đích đến cho mục tiêu tích lũy và "Quỹ Nhịn Thành Công" khi người dùng vượt qua cám dỗ mua sắm từ Khiên chặn chốt đơn trong SpendGuard.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Planning;

public sealed class SavingsGoal : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid? LinkedWalletId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Money TargetAmount { get; private set; } = Money.Zero();
    public Money CurrentAmount { get; private set; } = Money.Zero();
    public DateOnly? TargetDate { get; private set; }
    public SavingsGoalStatus Status { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public bool IsResistedFund { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public Money RemainingAmount
    {
        get
        {
            var diff = TargetAmount - CurrentAmount;
            return diff.IsNegative ? Money.Zero(TargetAmount.Currency) : diff;
        }
    }

    public decimal ProgressRatio =>
        TargetAmount.IsPositive
            ? Math.Min(1m, Math.Round(CurrentAmount.Amount / TargetAmount.Amount, 4, MidpointRounding.AwayFromZero))
            : 0m;

    private SavingsGoal()
    {
    }

    private SavingsGoal(
        Guid id,
        Guid userId,
        Guid? linkedWalletId,
        string name,
        string? description,
        Money targetAmount,
        Money currentAmount,
        DateOnly? targetDate,
        bool isResistedFund) : base(id)
    {
        UserId = userId;
        LinkedWalletId = linkedWalletId;
        Name = name;
        Description = description;
        TargetAmount = targetAmount;
        CurrentAmount = currentAmount;
        TargetDate = targetDate;
        IsResistedFund = isResistedFund;
        Status = currentAmount >= targetAmount ? SavingsGoalStatus.Completed : SavingsGoalStatus.Active;
        CompletedAt = Status == SavingsGoalStatus.Completed ? DateTimeOffset.UtcNow : null;
    }

    public static SavingsGoal Create(
        Guid userId,
        string name,
        Money targetAmount,
        DateOnly? targetDate = null,
        Guid? linkedWalletId = null,
        string? description = null,
        Money? initialAmount = null,
        bool isResistedFund = false)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Savings goal name is required.", "INVALID_GOAL_NAME");
        }

        ArgumentNullException.ThrowIfNull(targetAmount);
        if (!targetAmount.IsPositive)
        {
            throw new DomainException("Target amount must be greater than zero.", "INVALID_TARGET_AMOUNT");
        }

        var current = initialAmount ?? Money.Zero(targetAmount.Currency);
        current.EnsureSameCurrency(targetAmount);
        current.EnsureNonNegative();

        return new SavingsGoal(
            Guid.CreateVersion7(),
            userId,
            linkedWalletId,
            name.Trim(),
            description?.Trim(),
            targetAmount,
            current,
            targetDate,
            isResistedFund);
    }

    public void Contribute(Money amount, DateTimeOffset? contributedAt = null)
    {
        if (Status != SavingsGoalStatus.Active)
        {
            throw new DomainException("Can only contribute to an active savings goal.", "SAVINGS_GOAL_NOT_ACTIVE");
        }

        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Contribution amount must be positive.", "INVALID_CONTRIBUTION");
        }

        CurrentAmount += amount;
        RaiseDomainEvent(new SavingsGoalProgressUpdatedDomainEvent(
            Id,
            UserId,
            amount,
            CurrentAmount,
            TargetAmount));

        if (CurrentAmount >= TargetAmount)
        {
            Status = SavingsGoalStatus.Completed;
            CompletedAt = contributedAt ?? DateTimeOffset.UtcNow;
            RaiseDomainEvent(new SavingsGoalCompletedDomainEvent(Id, UserId, Name, TargetAmount));
        }
    }

    public void Withdraw(Money amount)
    {
        if (Status == SavingsGoalStatus.Cancelled)
        {
            throw new DomainException("Cannot withdraw from a cancelled savings goal.", "SAVINGS_GOAL_CANCELLED");
        }

        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Withdrawal amount must be positive.", "INVALID_WITHDRAWAL");
        }

        if (amount > CurrentAmount)
        {
            throw new DomainException("Withdrawal exceeds current savings goal balance.", "INSUFFICIENT_GOAL_BALANCE");
        }

        CurrentAmount -= amount;
        if (Status == SavingsGoalStatus.Completed && CurrentAmount < TargetAmount)
        {
            Status = SavingsGoalStatus.Active;
            CompletedAt = null;
        }
    }

    public void Pause()
    {
        if (Status is SavingsGoalStatus.Cancelled or SavingsGoalStatus.Completed)
        {
            throw new DomainException("Cannot pause a completed or cancelled savings goal.", "INVALID_GOAL_TRANSITION");
        }

        Status = SavingsGoalStatus.Paused;
    }

    public void Resume()
    {
        if (Status != SavingsGoalStatus.Paused)
        {
            throw new DomainException("Only paused savings goals can be resumed.", "INVALID_GOAL_TRANSITION");
        }

        Status = SavingsGoalStatus.Active;
    }

    public void Cancel()
    {
        if (Status == SavingsGoalStatus.Completed)
        {
            throw new DomainException("Cannot cancel a completed savings goal.", "INVALID_GOAL_TRANSITION");
        }

        Status = SavingsGoalStatus.Cancelled;
    }

    public void UpdateTarget(Money targetAmount, DateOnly? targetDate = null)
    {
        ArgumentNullException.ThrowIfNull(targetAmount);
        targetAmount.EnsureSameCurrency(TargetAmount);
        if (!targetAmount.IsPositive)
        {
            throw new DomainException("Target amount must be greater than zero.", "INVALID_TARGET_AMOUNT");
        }

        TargetAmount = targetAmount;
        TargetDate = targetDate;

        if (Status == SavingsGoalStatus.Active && CurrentAmount >= TargetAmount)
        {
            Status = SavingsGoalStatus.Completed;
            CompletedAt = DateTimeOffset.UtcNow;
            RaiseDomainEvent(new SavingsGoalCompletedDomainEvent(Id, UserId, Name, TargetAmount));
        }
        else if (Status == SavingsGoalStatus.Completed && CurrentAmount < TargetAmount)
        {
            Status = SavingsGoalStatus.Active;
            CompletedAt = null;
        }
    }
}
