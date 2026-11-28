using Aplication.Common;

namespace Aplication.Interface
{
    public interface IIdentityTransactionManager
    {
        Task<Result<T>> ExecuteAsync<T>(Func<Task<Result<T>>> action);
    }
}
