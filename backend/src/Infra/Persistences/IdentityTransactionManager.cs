using Application.Common;
using Application.Interface;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistences
{
    internal class IdentityTransactionManager(IdentityContext context) : IIdentityTransactionManager
    {
        public async Task<Result<T>> ExecuteAsync<T>(Func<Task<Result<T>>> action)
        {
            var strategy = context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                var result = await action();
                if (result.IsSuccess)
                    await transaction.CommitAsync();

                return result;
            });
        }
    }
}
