// =============================================================================
// File: IRepository.cs
// Mục đích: Định nghĩa abstraction repository đọc/ghi cho các Aggregate Root.
// Tác dụng: Kế thừa Ardalis.Specification.IRepositoryBase<T> và IReadRepository<T>
//           để phục vụ các thao tác CRUD và Specification ở tầng Application.
// =============================================================================
using Ardalis.Specification;
using SpendGuard.Domain.Primitives;

namespace SpendGuard.UseCases.Abstractions;

public interface IRepository<T> : IRepositoryBase<T>, IReadRepository<T> where T : AggregateRoot
{
}
