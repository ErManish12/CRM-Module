using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRM.UI.Helpers
{
    public class LogoutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            bool skipAuthorization =
            filterContext.ActionDescriptor
                .GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any()
            || filterContext.ActionDescriptor.ControllerDescriptor
                .GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any();

            if (skipAuthorization)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            var session = CommonHelper.ThisUserSession;

            // Check if session is null or doesn't have valid user info
            if (session == null ||
                session.LoginDetails == null ||
                session.LoginDetails.User == null ||
                string.IsNullOrEmpty(session.LoginDetails.User.UserRole))
            {
                // Prevent redirect loop if already on Logout or Login
                var currentController = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
                var currentAction = filterContext.ActionDescriptor.ActionName;
                

                if (!(currentController.Equals("Login", StringComparison.OrdinalIgnoreCase) &&
                      (currentAction.Equals("Index", StringComparison.OrdinalIgnoreCase) ||
                       currentAction.Equals("Logout", StringComparison.OrdinalIgnoreCase))))
                {
                    // Set a TempData message to show after redirect
                    filterContext.Controller.TempData["SessionTimeoutMessage"] = "Your session has expired. Please log in again.";
                    // Redirect to logout action
                    filterContext.Result = new RedirectToRouteResult(
                        new System.Web.Routing.RouteValueDictionary(
                            new { controller = "Login", action = "Index" }
                        )
                    );
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}