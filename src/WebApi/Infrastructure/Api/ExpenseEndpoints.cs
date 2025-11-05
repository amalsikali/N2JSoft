using System.Text.Json.Serialization;
using WebApi.Domain.Repositories;

namespace WebApi.Infrastructure.Api;

internal static class ExpenseEndpoints
{
    public sealed record CreateExpenseRequest
    {
        [JsonPropertyName("description")]
        public string? Description { get; init; }
        
        [JsonPropertyName("amount")]
        public required decimal Amount { get; init; }
     
        [JsonPropertyName("category")]
        public required string Category { get; init; }
   
        [JsonPropertyName("date")]
        public required DateTime Date { get; init; }
  }

    public sealed record ExpenseResponse
    {
        [JsonPropertyName("id")]
        public required Guid Id { get; init; }
      
        [JsonPropertyName("description")]
        public string? Description { get; init; }
    
        [JsonPropertyName("amount")]
        public required decimal Amount { get; init; }
        
        [JsonPropertyName("category")]
        public required string Category { get; init; }
        
        [JsonPropertyName("date")]
        public required DateTime Date { get; init; }
        
        [JsonPropertyName("created_at")]
        public required DateTime CreatedAt { get; init; }
        
        [JsonPropertyName("updated_at")]
        public required DateTime UpdatedAt { get; init; }
    }

    public sealed record PaginatedExpensesResponse
{
     [JsonPropertyName("data")]
        public required IReadOnlyList<ExpenseResponse> Data { get; init; }
     
        [JsonPropertyName("page")]
        public required int Page { get; init; }
        
    [JsonPropertyName("page_size")]
     public required int PageSize { get; init; }

        [JsonPropertyName("total_count")]
        public required int TotalCount { get; init; }
        
        [JsonPropertyName("total_pages")]
        public required int TotalPages { get; init; }
    }

    public static IEndpointRouteBuilder MapExpenseEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/expenses")
      .WithTags("Expenses");

        group.MapPost("/", async (CreateExpenseRequest request, IExpenseRepository repository, CancellationToken ct) =>
     {
    var expense = new Domain.Entities.Expense
      {
      Id = Guid.CreateVersion7(),
   Description = request.Description ?? string.Empty,
              Amount = request.Amount,
   Category = request.Category,
   Date = request.Date
   };

    var created = await repository.CreateAsync(expense, ct);

         var response = new ExpenseResponse
  {
     Id = created.Id,
       Description = created.Description,
     Amount = created.Amount,
      Category = created.Category,
       Date = created.Date,
     CreatedAt = created.CreatedAt,
     UpdatedAt = created.UpdatedAt
         };

  return Results.Created($"/expenses/{created.Id}", response);
        })
        .WithName("CreateExpense")
  .WithSummary("Create a new expense")
     .WithDescription("Creates a new expense record");

        group.MapGet("/", async (
   IExpenseRepository repository,
        int page = 1,
    int pageSize = 10,
          CancellationToken ct = default) =>
        {
            if (page < 1) page = 1;
     if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var expenses = await repository.GetAllAsync(page, pageSize, ct);
   var totalCount = await repository.CountAsync(ct);
  var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

       var response = new PaginatedExpensesResponse
    {
              Data = expenses.Select(e => new ExpenseResponse
  {
        Id = e.Id,
         Description = e.Description,
            Amount = e.Amount,
           Category = e.Category,
                 Date = e.Date,
   CreatedAt = e.CreatedAt,
         UpdatedAt = e.UpdatedAt
       }).ToList(),
  Page = page,
     PageSize = pageSize,
           TotalCount = totalCount,
       TotalPages = totalPages
         };

         return Results.Ok(response);
        })
   .WithName("GetExpenses")
        .WithSummary("Retrieve all expenses")
      .WithDescription("Retrieves all expenses with pagination support");

 group.MapGet("/{id:guid}", async (Guid id, IExpenseRepository repository, CancellationToken ct) =>
        {
       var expense = await repository.GetByIdAsync(id, ct);
     
            if (expense is null)
            {
     return Results.NotFound(new { message = $"Expense with ID {id} not found" });
       }

   var response = new ExpenseResponse
      {
   Id = expense.Id,
Description = expense.Description,
                Amount = expense.Amount,
      Category = expense.Category,
              Date = expense.Date,
          CreatedAt = expense.CreatedAt,
        UpdatedAt = expense.UpdatedAt
            };

            return Results.Ok(response);
        })
    .WithName("GetExpenseById")
.WithSummary("Retrieve a specific expense")
        .WithDescription("Retrieves a specific expense by its ID");

      return endpoints;
    }
}
