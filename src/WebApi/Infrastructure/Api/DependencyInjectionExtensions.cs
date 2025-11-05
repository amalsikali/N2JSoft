using WebApi.Domain.Repositories;
using WebApi.Infrastructure.Persistence.Repositories;

namespace WebApi.Infrastructure.Api;

internal static class DependencyInjectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        return services;
    }
}