using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProyectoAplicacionWeb.Filters
{
    /// <summary>
    /// Redirige al Login si no hay sesión activa.
    /// Úsalo en controladores o actions que requieran autenticación.
    /// </summary>
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;

            if (string.IsNullOrEmpty(session.GetString("UserId")))
            {
                var returnUrl = context.HttpContext.Request.Path;
                context.Result = new RedirectToActionResult("Login", "Account",
                    new { returnUrl });
            }

            base.OnActionExecuting(context);
        }
    }
}