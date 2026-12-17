// =============================================================================
// File: FinanceEnums.cs
// Mục đích: Tập hợp toàn bộ các enum phân loại trạng thái và cấu hình nghiệp vụ cho 5 Bounded Contexts (Identity, Ledger, Planning, Ingestion, Behavioral).
// Tác dụng: Chuẩn hóa các giá trị hữu hạn như loại ví (hỗ trợ CreditCard), nguồn nạp dữ liệu, mức độ cà khịa (RoastTone), quyết định Khiên chặn chốt đơn (ImpulseDecision) xuyên suốt toàn hệ thống.
// =============================================================================

namespace SpendGuard.Domain.Enums;

// Identity
public enum BudgetStrictnessLevel
{
    Relaxed = 0,
    Balanced = 1,
    Strict = 2,
    Savage = 3
}

public enum RoastTone
{
    Gentle = 0,
    Witty = 1,
    Sarcastic = 2,
    Brutal = 3
}

public enum PayCycle
{
    Weekly = 0,
    BiWeekly = 1,
    Monthly = 2
}

// Ledger
public enum WalletType
{
    Cash = 0,
    BankAccount = 1,
    EWallet = 2,
    CreditCard = 3,
    Investment = 4,
    Savings = 5
}

public enum CategoryType
{
    Expense = 0,
    Income = 1,
    Transfer = 2
}

public enum TransactionType
{
    Expense = 0,
    Income = 1,
    Transfer = 2
}

public enum TransactionSource
{
    Manual = 0,
    Sms = 1,
    Email = 2,
    Notification = 3,
    BankSync = 4,
    ReceiptOcr = 5,
    Recurring = 6,
    CsvImport = 7,
    TelegramBot = 8,
    IosShortcut = 9
}

public enum TransactionStatus
{
    Pending = 0,
    Cleared = 1,
    Reconciled = 2,
    Voided = 3
}

// Planning
public enum BudgetPeriod
{
    Weekly = 0,
    Monthly = 1,
    Quarterly = 2,
    Yearly = 3
}

public enum BudgetAlertLevel
{
    None = 0,
    Warning = 1,
    Exceeded = 2
}

public enum SavingsGoalStatus
{
    Active = 0,
    Completed = 1,
    Paused = 2,
    Cancelled = 3
}

public enum RecurrenceFrequency
{
    Daily = 0,
    Weekly = 1,
    BiWeekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5
}

// Ingestion
public enum IngestionChannel
{
    Sms = 0,
    Email = 1,
    PushNotification = 2,
    BankWebhook = 3,
    ReceiptOcr = 4,
    FileImport = 5,
    TelegramBot = 6,
    IosShortcut = 7,
    ManualQuickAdd = 8
}

public enum IngestionStatus
{
    Received = 0,
    Parsed = 1,
    Duplicate = 2,
    Failed = 3,
    RequiresReview = 4
}

public enum RuleMatchType
{
    Contains = 0,
    StartsWith = 1,
    EndsWith = 2,
    Exact = 3,
    Regex = 4
}

// Behavioral
public enum ImpulseDecision
{
    Pending = 0,
    Resisted = 1,
    Purchased = 2,
    Expired = 3
}

public enum RoastTriggerType
{
    ImpulsePurchase = 0,
    BudgetWarning = 1,
    BudgetExceeded = 2,
    LateNightSpending = 3,
    WeeklySummary = 4,
    StreakBroken = 5,
    Custom = 6,
    BurnRateRed = 7,
    PaydaySplurge = 8,
    RepeatHabit = 9,
    WorkHours = 10,
    GoodStreak = 11
}

public enum RoastFeedback
{
    None = 0,
    Helpful = 1,
    Funny = 2,
    TooHarsh = 3,
    Ignored = 4
}
