namespace Gov_Service_Request_Portal.Core.Common;

public class ServiceResult<T>
{
    private ServiceResult(T? value, bool isSuccess, OperationErrorType? errorType, string? errorMessage)
    {
        Value = value;
        IsSuccess = isSuccess;
        ErrorType = errorType;
        ErrorMessage = errorMessage;
    }

    public T? Value { get; }

    public bool IsSuccess { get; }

    public OperationErrorType? ErrorType { get; }

    public string? ErrorMessage { get; }

    public static ServiceResult<T> Success(T value)
    {
        return new ServiceResult<T>(value, true, null, null);
    }

    public static ServiceResult<T> Failure(OperationErrorType errorType, string errorMessage)
    {
        return new ServiceResult<T>(default, false, errorType, errorMessage);
    }
}
