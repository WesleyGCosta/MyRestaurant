using Application.Common;

namespace Application.Interface
{
    public interface IIdentityTransactionManager
    {
        Task<Result<T>> ExecuteAsync<T>(Func<Task<Result<T>>> action);
    }
}
