using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Helpers;

public class CustomAuthorizeForMVCAttribute(string role = Roles.Admin) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.User.Identity.IsAuthenticated)
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (!context.HttpContext.User.IsInRole(role))
        {
            context.Result = new ForbidResult();
            return;
        }

        base.OnActionExecuting(context);
    }
}