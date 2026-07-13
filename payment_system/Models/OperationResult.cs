namespace PaymentSystem.Models;

public class OperationResult
{
    public OperationResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public bool IsSuccess { get; }
    public string Message { get; }
}

public class OperationResult<T> : OperationResult
{
    public OperationResult(bool isSuccess, string message, T? value)
        : base(isSuccess, message)
    {
        Value = value;
    }

    public T? Value { get; }
}
