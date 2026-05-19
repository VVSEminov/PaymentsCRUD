using Asp.Versioning;

namespace PaymentsCRUD.src.Shared
{
    public static class ApiVersions
    {
        public const string V1 = "1.0";
        public static readonly ApiVersion V1ApiVersion = new(1, 0);

        public static string GetRouteVersion(ApiVersion apiVersion) => apiVersion.ToString().Split('.')[0];
    }
}