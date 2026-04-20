using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProyectoAplicacionWeb.Filters
{
    /// <summary>
    /// Redirige a AccessDenied si el usuario no es Admin.
    /// Si no hay sesión activa, redirige al Login.
    /// </summary>
    public class RequireAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var userId = session.GetString("UserId");
            var userType = session.GetString("UserType");

            // Sin sesión → Login
            if (string.IsNullOrEmpty(userId))
            {
                var returnUrl = context.HttpContext.Request.Path;
                context.Result = new RedirectToActionResult("Login", "Account",
                    new { returnUrl });
                return;
            }

            // Con sesión pero no es Admin → AccesDenied
            if (!string.Equals(userType, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}

//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;

//namespace ProyectoAplicacionWeb.Filters
//{
//    /// <summary>
//    /// Permite el acceso solo si el usuario tiene rol "Admin".
//    /// Combínalo siempre con [RequireLogin].
//    /// </summary>
//    public class RequireAdminAttribute : ActionFilterAttribute
//    {
//        public override void OnActionExecuting(ActionExecutingContext context)
//        {
//            var userType = context.HttpContext.Session.GetString("UserType");

//            if (!string.Equals(userType, "Admin", StringComparison.OrdinalIgnoreCase))
//            {
//                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
//            }

//            base.OnActionExecuting(context);
//        }
//    }
//}