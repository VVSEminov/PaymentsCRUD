using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PaymentsCRUD.src.Shared;

namespace PaymentsCRUD.src.Api.Results
{
    public static class VersionedApiResponseHelper
    {
        public static IActionResult CreatedAtVersionedAction(this ControllerBase controller, string actionName, object? routeValues, object value)
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(actionName);
            ArgumentNullException.ThrowIfNull(value);

            return controller.CreatedAtAction(actionName, controller.WithRequestedApiVersion(routeValues), value);
        }

        public static RouteValueDictionary WithRequestedApiVersion(this ControllerBase controller, object? routeValues = null)
        {
            ArgumentNullException.ThrowIfNull(controller);

            var values = routeValues is null ? new RouteValueDictionary() : new RouteValueDictionary(routeValues);
            values["version"] = controller.RouteData.Values["version"]?.ToString() ?? ApiVersions.GetRouteVersion(ApiVersions.V1ApiVersion);
            return values;
        }
    }
}
