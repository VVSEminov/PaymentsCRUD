namespace PaymentsCRUD.src.Shared.Exceptions
{
    public sealed class ConflictAppException : AppException
    {
        public ConflictAppException(string message) : base(message)
        {
        }
    }
}
