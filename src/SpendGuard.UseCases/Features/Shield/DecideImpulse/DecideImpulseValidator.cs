// =============================================================================
// File: DecideImpulseValidator.cs
// Mục đích: Khung Validator FluentValidation cho DecideImpulseCommand.
// Tác dụng: Sẽ kiểm tra CheckId và giá trị ImpulseDecision hợp lệ trước khi xử lý.
// =============================================================================
using FluentValidation;

namespace SpendGuard.UseCases.Features.Shield.DecideImpulse;

public sealed class DecideImpulseValidator : AbstractValidator<DecideImpulseCommand>
{
    public DecideImpulseValidator()
    {
    }
}
