namespace PaymentsCRUD.src.Shared.Enums
{
    public enum OrderStatus
    {
        Created,
        Validating,
        InventoryReserved,
        PaymentProcessed,
        FraudScored,
        Shipping,
        Completed,
        Failed,
        Pending
    }

    public static class OrderStatusExtensions
    {
        public static bool IsFinal(this OrderStatus status)
        {
            return status == OrderStatus.Completed || status == OrderStatus.Failed;
        }
    }
}
