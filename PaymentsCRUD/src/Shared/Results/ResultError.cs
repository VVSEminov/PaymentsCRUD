namespace PaymentsCRUD.src.Shared.Results
{
    public sealed record ResultError(string Code, string Message)
    {
        public static ResultError Validation(string message) => new(nameof(Validation), message);
        public static ResultError NotFound(string message) => new(nameof(NotFound), message);
        public static ResultError Conflict(string message) => new(nameof(Conflict), message);
        public static ResultError Unexpected(string message) => new(nameof(Unexpected), message);
    }
}