using UUIDNext;

namespace PaymentsCRUD.src.Shared.Infrastructure.Ids
{
    public sealed class UuidV8ExternalIdGenerator : IExternalIdGenerator
    {
        public string Create()
        {
            return Uuid.NewDatabaseFriendly(Database.SqlServer).ToString();
        }
    }
}
