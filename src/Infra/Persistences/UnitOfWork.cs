using Aplication.Interface;
using Infra.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Persistences
{
    internal class UnitOfWork(DataContext dbContext) : IUnitOfWork
    {
        private readonly DataContext _dbContext = dbContext;

        public async Task<int> CommitAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
