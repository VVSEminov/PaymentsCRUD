namespace PaymentsCRUD.src.Shared.Exceptions
{
    public sealed class NotFoundAppException : AppException
    {
        public NotFoundAppException(string message) : base(message)
        {
        }
    }
}
