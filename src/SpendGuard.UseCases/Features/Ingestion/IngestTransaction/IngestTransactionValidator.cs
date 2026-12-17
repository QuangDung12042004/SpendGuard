// =============================================================================
// File: IngestTransactionValidator.cs
// Mục đích: Khung Validator FluentValidation cho IngestTransactionCommand.
// Tác dụng: Sẽ chứa các quy tắc kiểm tra tính hợp lệ của RawText và Channel
//           trước khi Command đi vào Handler.
// =============================================================================
using FluentValidation;

namespace SpendGuard.UseCases.Features.Ingestion.IngestTransaction;

public sealed class IngestTransactionValidator : AbstractValidator<IngestTransactionCommand>
{
    public IngestTransactionValidator()
    {
    }
}
