// =============================================================================
// File: DomainException.cs
// Mục đích: Định nghĩa lớp ngoại lệ DomainException kèm mã lỗi chuẩn hóa (Code) khi vi phạm quy tắc nghiệp vụ miền.
// Tác dụng: Bảo vệ tính bất biến (invariants) của tầng Domain thuần trong SpendGuard (như số tiền âm, lệch tiền tệ, vượt hạn mức tín dụng) tách biệt hoàn toàn với tầng hạ tầng và HTTP.
// =============================================================================

namespace SpendGuard.Domain.Primitives;

/// <summary>
/// Represents a violation of a domain invariant or business rule.
/// </summary>
public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "DOMAIN_RULE_VIOLATION")
        : base(message)
    {
        Code = string.IsNullOrWhiteSpace(code) ? "DOMAIN_RULE_VIOLATION" : code;
    }

    public DomainException(string message, Exception innerException, string code = "DOMAIN_RULE_VIOLATION")
        : base(message, innerException)
    {
        Code = string.IsNullOrWhiteSpace(code) ? "DOMAIN_RULE_VIOLATION" : code;
    }
}
