// =============================================================================
// File: IReadRepository.cs
// Mục đích: Định nghĩa abstraction repository chỉ đọc cho các Aggregate Root.
// Tác dụng: Kế thừa Ardalis.Specification.IReadRepositoryBase<T> giúp tầng UseCases
//           truy vấn dữ liệu qua Specification mà không phụ thuộc EF Core.
// =============================================================================
using Ardalis.Specification;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.UseCases.Abstractions;

public interface IReadRepository<T> : IReadRepositoryBase<T> where T : AggregateRoot
{
}
