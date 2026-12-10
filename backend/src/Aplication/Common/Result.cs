namespace Application.Common
{
    public abstract class Result(bool isSuccess, string message)
    {
        public bool IsSuccess { get; private set; } = isSuccess;
        public bool IsFailure { get; private set; } = !isSuccess;
        public string Message { get; private set; } = message;
    }

    public class Result<T>(bool isSuccess, string message, T? data) : Result(isSuccess, message)
    {
        public T? Data { get; private set; } = data;

        public static Result<T> Success(T? data) => new(true, string.Empty, data);
        public static Result<T> Success() => new(true, string.Empty, default);
        public static Result<T> Failure(string message) => new(false, message, default);
        public static Result<T> Failure(IEnumerable<string> messages) => new(false, string.Join(", ", messages), default);
    }
}
