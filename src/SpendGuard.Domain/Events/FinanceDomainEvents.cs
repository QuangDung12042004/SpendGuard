// =============================================================================
// File: FinanceDomainEvents.cs
// Mục đích: Định nghĩa toàn bộ các Domain Events (record kế thừa DomainEventBase) cho 5 Bounded Contexts trong SpendGuard.
// Tác dụng: Giúp các thành phần hệ thống phản ứng bất đồng bộ sau khi lưu DB (ghi nhận giao dịch, vượt ngưỡng ngân sách EMA, Khiên chặn chốt đơn, cà khịa) mà không tạo phụ thuộc chéo giữa các Aggregate.
// =============================================================================

using SpendGuard.Domain.Enums;
using SpendGuard.Domain.Primitives;
using SpendGuard.Domain.ValueObjects;

namespace SpendGuard.Domain.Events;

// Identity
public sealed record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    string DefaultCurrency) : DomainEventBase;

public sealed record BudgetProfileUpdatedDomainEvent(
    Guid ProfileId,
    Guid UserId,
    Money MonthlyIncomeTarget,
    BudgetStrictnessLevel StrictnessLevel) : DomainEventBase;

// Ledger
public sealed record WalletCreatedDomainEvent(
    Guid WalletId,
    Guid UserId,
    string Name,
    Money InitialBalance) : DomainEventBase;

public sealed record WalletBalanceChangedDomainEvent(
    Guid WalletId,
    Guid UserId,
    Money PreviousBalance,
    Money NewBalance,
    string Reason) : DomainEventBase;

public sealed record TransactionRecordedDomainEvent(
    Guid TransactionId,
    Guid UserId,
    Guid WalletId,
    Guid? CategoryId,
    TransactionType Type,
    Money Amount,
    DateTimeOffset OccurredAt) : DomainEventBase;

public sealed record TransactionVoidedDomainEvent(
    Guid TransactionId,
    Guid UserId,
    Guid WalletId,
    Money Amount,
    string? Reason) : DomainEventBase;

// Planning
public sealed record CategoryBudgetThresholdReachedDomainEvent(
    Guid CategoryBudgetId,
    Guid UserId,
    Guid CategoryId,
    BudgetAlertLevel AlertLevel,
    Money SpentAmount,
    Money LimitAmount,
    decimal UtilizationRatio) : DomainEventBase;

public sealed record CategoryBudgetEmaUpdatedDomainEvent(
    Guid CategoryBudgetId,
    Guid UserId,
    Guid CategoryId,
    Money PreviousEma,
    Money NewEma,
    decimal Alpha) : DomainEventBase;

public sealed record SavingsGoalProgressUpdatedDomainEvent(
    Guid SavingsGoalId,
    Guid UserId,
    Money Contribution,
    Money CurrentAmount,
    Money TargetAmount) : DomainEventBase;

public sealed record SavingsGoalCompletedDomainEvent(
    Guid SavingsGoalId,
    Guid UserId,
    string GoalName,
    Money TargetAmount) : DomainEventBase;

public sealed record RecurringRuleExecutedDomainEvent(
    Guid RecurringRuleId,
    Guid UserId,
    DateTimeOffset ExecutedAt,
    DateTimeOffset NextRunAt) : DomainEventBase;

// Ingestion
public sealed record IngestionParsedDomainEvent(
    Guid IngestionLogId,
    Guid UserId,
    Guid? MatchedTemplateId,
    Guid CreatedTransactionId) : DomainEventBase;

public sealed record IngestionFailedDomainEvent(
    Guid IngestionLogId,
    Guid UserId,
    IngestionChannel Channel,
    string ErrorReason) : DomainEventBase;

// Behavioral
public sealed record ImpulseCheckCreatedDomainEvent(
    Guid ImpulseCheckId,
    Guid UserId,
    string ItemName,
    Money EstimatedCost,
    DateTimeOffset CoolingOffUntil) : DomainEventBase;

public sealed record ImpulseCheckResolvedDomainEvent(
    Guid ImpulseCheckId,
    Guid UserId,
    ImpulseDecision Decision,
    Money EstimatedCost) : DomainEventBase;

public sealed record UserRoastedDomainEvent(
    Guid RoastHistoryId,
    Guid UserId,
    RoastTriggerType TriggerType,
    RoastTone Tone,
    Guid? RelatedTransactionId) : DomainEventBase;
