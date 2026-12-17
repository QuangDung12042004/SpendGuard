// =============================================================================
// File: RecentTransactionsByUserSpec.cs
// Mục đích: Khung Specification truy vấn danh sách giao dịch gần đây theo người dùng.
// Tác dụng: Sử dụng Ardalis.Specification để đóng gói tiêu chí lọc và sắp xếp
//           giao dịch của một UserId mà không rò rỉ logic truy vấn ra ngoài UseCases.
// =============================================================================
using Ardalis.Specification;
using SpendGuard.Domain.Aggregates.Ledger;

namespace SpendGuard.UseCases.Specifications.Transactions;

public sealed class RecentTransactionsByUserSpec : Specification<Transaction>
{
    public RecentTransactionsByUserSpec()
    {
    }
}
