// =============================================================================
// File: IngestTransactionResult.cs
// Mục đích: Định nghĩa DTO kết quả trả về sau khi nạp giao dịch hợp nhất.
// Tác dụng: Trả về thông tin giao dịch vừa tạo, cờ trùng lặp/cần duyệt, Snapshot
//           hạn mức ngày (DailySafeToSpend, BRI) và câu thoại Roast (nếu kích hoạt).
// =============================================================================
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Features.Ingestion.IngestTransaction;

public sealed record IngestTransactionResult(
    Guid TransactionId,
    Guid IngestionLogId,
    decimal Amount,
    string Currency,
    TransactionType Type,
    bool NeedsReview,
    bool IsDuplicate,
    decimal DailySafeToSpend,
    decimal BurnRateIndex,
    string? RoastMessage);
