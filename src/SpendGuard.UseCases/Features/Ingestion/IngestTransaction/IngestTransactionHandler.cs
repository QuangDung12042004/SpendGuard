// =============================================================================
// File: IngestTransactionHandler.cs
// Mục đích: Khung Handler xử lý IngestTransactionCommand theo mô hình Mediator.
// Tác dụng: Sẽ điều phối NaturalTextParser, DedupeHash, IUnitOfWork, DailyLimitCalculator
//           và ContextualRoastEngine ở giai đoạn cài đặt nghiệp vụ.
// =============================================================================
using Mediator;

namespace SpendGuard.UseCases.Features.Ingestion.IngestTransaction;

public sealed class IngestTransactionHandler
    : ICommandHandler<IngestTransactionCommand, IngestTransactionResult>
{
    public ValueTask<IngestTransactionResult> Handle(
        IngestTransactionCommand command,
        CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
