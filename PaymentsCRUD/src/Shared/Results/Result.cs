namespace PaymentsCRUD.src.Shared.Results
{
    public class Result
    {
        protected Result(bool isSuccess, ResultError? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public ResultError? Error { get; }

        public static Result Success() => new(true, null);

        public static Result Failure(ResultError error)
        {
            ArgumentNullException.ThrowIfNull(error);

            return new Result(false, error);
        }
    }

    public sealed class Result<T> : Result
    {
        private Result(T? value, bool isSuccess, ResultError? error) : base(isSuccess, error)
        {
            Value = value;
        }

        public T? Value { get; }

        public static Result<T> Success(T value) => new(value, true, null);

        public static new Result<T> Failure(ResultError error)
        {
            ArgumentNullException.ThrowIfNull(error);

            return new Result<T>(default, false, error);
        }
    }
}