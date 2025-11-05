using WebApi.Domain.Entities;

namespace WebApi.Domain.Repositories;

internal interface IExpenseRepository
{
    Task<Expense> CreateAsync(Expense expense, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Expense>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
