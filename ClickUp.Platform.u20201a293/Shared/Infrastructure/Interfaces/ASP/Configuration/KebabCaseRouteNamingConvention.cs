using ClickUp.Platform.u20201a293.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Interfaces.ASP.Configuration;

public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
        {
            if (selector.AttributeRouteModel != null) continue;

            selector.AttributeRouteModel = new AttributeRouteModel
            {
                Template = controller.ControllerName.ToKebabCase()
            };
        }
    }
}