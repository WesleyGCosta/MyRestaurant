namespace Domain.Exceptions
{
    public class BusinessException(string message, string paramName) : Exception(message)
    {
        public string ParamName { get; } = paramName;
    }
}
