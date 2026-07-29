namespace ArticleSys.SharedContext;

public struct Result<T>
{
    private Result(T value, string errorMsg, bool isSucess)
    {
        _value = value;
        _errorMsg = errorMsg;
        IsSucess = isSucess;
    }

    private readonly T? _value;
    private readonly string _errorMsg;
    public readonly bool IsSucess { get; }
    public readonly bool IsFailure => !IsSucess;

    public T Value
    {
        get => IsSucess ? _value! : throw new InvalidOperationException("Can not acess fail result value");
    }

    public string ErrorMsg
    {
        get => IsFailure ? _errorMsg! : throw new InvalidOperationException("Can not acess errorMsg from a Success result");
    }

    public static Result<T> Success(T value) => new Result<T>(value, null!, true);
    public static Result<T> Failure(string errorMsg) => new Result<T>(default!, errorMsg, false);
}

public struct Result
{
    private readonly string? _errorMsg;
    public readonly bool IsSucess { get; }
    public readonly bool IsFailure => !IsSucess;

    private Result(string errorMsg, bool isSuccess)
    {
        _errorMsg = errorMsg;
        IsSucess = isSuccess;
    }

    public string ErrorMsg
    {
        get => IsFailure ? _errorMsg! : throw new InvalidOperationException("Can not acess errorMsg from a Success result");
    }

    public static Result Success() => new Result(null!, true);
    public static Result Failure(string errorMsg) => new Result(errorMsg, false);
}

