using Microsoft.EntityFrameworkCore;
using WebApi.Domain.Entities;
using WebApi.Domain.Repositories;

namespace WebApi.Infrastructure.Persistence.Repositories;

internal sealed class ExpenseRepository(AppDbContext context) : IExpenseRepository
{
    public async Task<Expense> CreateAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        expense.CreatedAt = DateTime.UtcNow;
        expense.UpdatedAt = DateTime.UtcNow;
        
        context.Expenses.Add(expense);
        await context.SaveChangesAsync(cancellationToken);
        
        return expense;
    }

    public async Task<IReadOnlyList<Expense>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await context.Expenses
      .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
  }

    public async Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Expenses
     .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
   return await context.Expenses.CountAsync(cancellationToken);
    }
}
