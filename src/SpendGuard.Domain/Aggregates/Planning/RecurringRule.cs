// =============================================================================
// File: RecurringRule.cs
// Mục đích: Định nghĩa Aggregate Root RecurringRule quản lý lịch thu/chi định kỳ (ngày, tuần, 2 tuần, tháng, quý, năm) và tự động tính NextRunAt.
// Tác dụng: Hỗ trợ tự động hóa hóa đơn/lương định kỳ trong Bounded Context Planning (Phase 2), giúp giảm thao tác nhập liệu lặp lại và khóa định phí chính xác.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Events;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Aggregates.Planning;

public sealed class RecurringRule : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid WalletId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public TransactionType TransactionType { get; private set; }
    public Money Amount { get; private set; } = Money.Zero();
    public RecurrenceFrequency Frequency { get; private set; }
    public int Interval { get; private set; }
    public DateTimeOffset StartDate { get; private set; }
    public DateTimeOffset? EndDate { get; private set; }
    public DateTimeOffset NextRunAt { get; private set; }
    public DateTimeOffset? LastRunAt { get; private set; }
    public bool AutoCreateTransaction { get; private set; }
    public bool IsActive { get; private set; }

    private RecurringRule()
    {
    }

    private RecurringRule(
        Guid id,
        Guid userId,
        Guid walletId,
        Guid? categoryId,
        string title,
        TransactionType transactionType,
        Money amount,
        RecurrenceFrequency frequency,
        int interval,
        DateTimeOffset startDate,
        DateTimeOffset? endDate,
        bool autoCreateTransaction) : base(id)
    {
        UserId = userId;
        WalletId = walletId;
        CategoryId = categoryId;
        Title = title;
        TransactionType = transactionType;
        Amount = amount;
        Frequency = frequency;
        Interval = interval;
        StartDate = startDate;
        EndDate = endDate;
        NextRunAt = startDate;
        AutoCreateTransaction = autoCreateTransaction;
        IsActive = true;
    }

    public static RecurringRule Create(
        Guid userId,
        Guid walletId,
        string title,
        TransactionType transactionType,
        Money amount,
        RecurrenceFrequency frequency,
        DateTimeOffset startDate,
        int interval = 1,
        DateTimeOffset? endDate = null,
        Guid? categoryId = null,
        bool autoCreateTransaction = true)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.", "INVALID_USER_ID");
        }

        if (walletId == Guid.Empty)
        {
            throw new DomainException("WalletId is required.", "INVALID_WALLET_ID");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Recurring rule title is required.", "INVALID_RECURRING_TITLE");
        }

        if (transactionType == TransactionType.Transfer)
        {
            throw new DomainException("Recurring rule only supports Expense or Income transactions.", "INVALID_RECURRING_TYPE");
        }

        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Recurring amount must be positive.", "INVALID_RECURRING_AMOUNT");
        }

        if (interval < 1)
        {
            throw new DomainException("Recurrence interval must be at least 1.", "INVALID_INTERVAL");
        }

        if (endDate.HasValue && endDate.Value < startDate)
        {
            throw new DomainException("EndDate cannot be earlier than StartDate.", "INVALID_DATE_RANGE");
        }

        return new RecurringRule(
            Guid.CreateVersion7(),
            userId,
            walletId,
            categoryId,
            title.Trim(),
            transactionType,
            amount,
            frequency,
            interval,
            startDate,
            endDate,
            autoCreateTransaction);
    }

    public bool IsDue(DateTimeOffset asOf) => IsActive && asOf >= NextRunAt;

    public void MarkExecuted(DateTimeOffset executedAt)
    {
        if (!IsActive)
        {
            throw new DomainException("Cannot execute an inactive recurring rule.", "RECURRING_RULE_INACTIVE");
        }

        LastRunAt = executedAt;
        var next = AdvanceDate(NextRunAt, Frequency, Interval);
        NextRunAt = next;

        if (EndDate.HasValue && NextRunAt > EndDate.Value)
        {
            IsActive = false;
        }

        RaiseDomainEvent(new RecurringRuleExecutedDomainEvent(Id, UserId, executedAt, NextRunAt));
    }

    public void Pause() => IsActive = false;

    public void Resume(DateTimeOffset? nextRunAt = null)
    {
        if (nextRunAt.HasValue)
        {
            if (EndDate.HasValue && nextRunAt.Value > EndDate.Value)
            {
                throw new DomainException("NextRunAt cannot be after EndDate.", "INVALID_DATE_RANGE");
            }

            NextRunAt = nextRunAt.Value;
        }

        IsActive = true;
    }

    public void UpdateAmount(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        amount.EnsureSameCurrency(Amount);
        if (!amount.IsPositive)
        {
            throw new DomainException("Recurring amount must be positive.", "INVALID_RECURRING_AMOUNT");
        }

        Amount = amount;
    }

    private static DateTimeOffset AdvanceDate(DateTimeOffset current, RecurrenceFrequency frequency, int interval) =>
        frequency switch
        {
            RecurrenceFrequency.Daily => current.AddDays(interval),
            RecurrenceFrequency.Weekly => current.AddDays(7 * interval),
            RecurrenceFrequency.BiWeekly => current.AddDays(14 * interval),
            RecurrenceFrequency.Monthly => current.AddMonths(interval),
            RecurrenceFrequency.Quarterly => current.AddMonths(3 * interval),
            RecurrenceFrequency.Yearly => current.AddYears(interval),
            _ => throw new DomainException($"Unsupported frequency '{frequency}'.", "INVALID_FREQUENCY")
        };
}
