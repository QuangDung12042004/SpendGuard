// =============================================================================
// File: IngestTransactionCommand.cs
// Mục đích: Định nghĩa Command cho cổng nạp giao dịch hợp nhất (POST /api/v1/ingest).
// Tác dụng: Tiếp nhận dữ liệu thô từ Telegram, iOS Shortcut, SMS hoặc Web Quick-Add
//           để đưa qua luồng phân tích và lưu trữ giao dịch.
// =============================================================================
using Mediator;
using SpendGuard.Domain.Enums;

namespace SpendGuard.UseCases.Features.Ingestion.IngestTransaction;

public sealed record IngestTransactionCommand(
    string RawText,
    IngestionChannel Channel,
    Guid? WalletId = null,
    string? Sender = null,
    string? ExternalReference = null) : ICommand<IngestTransactionResult>;
