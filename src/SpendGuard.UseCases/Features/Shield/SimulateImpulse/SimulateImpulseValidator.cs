// =============================================================================
// File: SimulateImpulseValidator.cs
// Mục đích: Khung Validator FluentValidation cho SimulateImpulseCommand.
// Tác dụng: Sẽ kiểm tra giá trị Amount dương và tên món đồ hợp lệ trước khi mô phỏng.
// =============================================================================
using FluentValidation;

namespace SpendGuard.UseCases.Features.Shield.SimulateImpulse;

public sealed class SimulateImpulseValidator : AbstractValidator<SimulateImpulseCommand>
{
    public SimulateImpulseValidator()
    {
    }
}
