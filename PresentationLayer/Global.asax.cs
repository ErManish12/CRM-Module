using CRM.BusinessLayer;
using CRM.Common;
using CRM.Models;
using System;
using System.Configuration;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace CRM.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error(Object sender, EventArgs e)
        {
            string showFriendError = ConfigurationManager.AppSettings["showFriendlyError"];
            if (string.IsNullOrEmpty(showFriendError) || showFriendError == "true")
            {
                ExceptionLoggerBL exceptionLoggerBLL;
                var exception = Server.GetLastError();
                if (exception == null)
                {
                    return;
                }

                string currentUser = "SystemUser";
                //if (ExtentionHelpers.AnyOrNotNull(Request.Headers["SM_USER"]))
                //{
                //    if (Request.Headers["SM_USER"].Contains('\\'))
                //    {
                //        currentUser = Request.Headers["SM_USER"].Split('\\')[1];
                //    }
                //    else
                //    {
                //        currentUser = Request.Headers["SM_USER"];
                //    }
                //}
                //else if (ExtentionHelpers.AnyOrNotNull(Request.Headers["sm_user"]))
                //{
                //    if (Request.Headers["sm_user"].Contains('\\'))
                //    {
                //        currentUser = Request.Headers["sm_user"].Split('\\')[1];
                //    }
                //    else
                //    {
                //        currentUser = Request.Headers["sm_user"];
                //    }
                //}

                string errorUrl = HttpContext.Current.Request.Url.OriginalString;
                //url = ((MvcApplication)sender).Context.Request.Url.OriginalString;

                HttpException httpException = exception as HttpException;
                string httpCode = string.Empty;

                try
                {
                    if (httpException != null)
                    {
                        httpCode = httpException.GetHttpCode().ToString();
                    }

                    Guid errorGuid;
                    if (Session["SessionGuid"] == null)
                    {
                        errorGuid = Guid.NewGuid();
                        Session["SessionGuid"] = errorGuid;
                    }
                    else
                    {
                        errorGuid = (Guid)Session["SessionGuid"];
                    }

                    //  Create Exception Logger Entity Class object.
                    ExceptionLogger objExceptionLogger = new ExceptionLogger();
                    // Fill entity
                    objExceptionLogger.SessionGuid = errorGuid;
                    objExceptionLogger.AppUrl = errorUrl;
                    objExceptionLogger.ExceptionArea = "Application Level";
                    objExceptionLogger.ExceptionMessage = exception.Message;
                    if (exception.InnerException != null && !string.IsNullOrWhiteSpace(exception.InnerException.Message))
                    {
                        objExceptionLogger.ExceptionMessage += " :: InnerException-Message :: >>>>>> " + exception.InnerException.Message;
                    }
                    objExceptionLogger.ExceptionDetail = exception.StackTrace + " :: InnerException :: >>>>>> " + exception.InnerException + ":: httpCode ::" + httpCode;
                    objExceptionLogger.ApplicationName = ConfigurationManager.AppSettings["ApplicationName"];
                    objExceptionLogger.ServerName = ConfigurationManager.AppSettings["ServerName"];
                    objExceptionLogger.CreatedBy = currentUser;
                    objExceptionLogger.CreatedDateTime = System.DateTime.Now;

                    // Log the error!!
                    exceptionLoggerBLL = new ExceptionLoggerBL();
                    exceptionLoggerBLL.SaveErrorLogDetails(objExceptionLogger);

                    Server.ClearError();

                    // Redirect to Eror Handler
                    RedirectToErrorHandle();
                }
                catch (Exception ex)
                {
                    TextLogging.WriteInText(ex.Message + ":: InnerException NoDBLog ::" + ex.InnerException);
                    Server.ClearError();
                    RedirectToErrorHandle();
                }
            }
        }

        public void RedirectToErrorHandle()
        {
            var routeData = new RouteData();
            routeData.Values["controller"] = "Error";
            routeData.Values["action"] = "Index";
            Response.StatusCode = 500;

            IController controller = new CRM.UI.Controllers.ErrorController();
            var rc = new RequestContext(new HttpContextWrapper(Context), routeData);
            controller.Execute(rc);
        }

        protected void Application_End(Object sender, EventArgs e)
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                Session["SessionGuid"] = null;
            }
        }
    }
}
