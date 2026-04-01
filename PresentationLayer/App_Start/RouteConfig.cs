using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CRM.UI
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //routes.MapRoute(
            //    name: "Default",
            //    url: "{controller}/{action}",
            //    defaults: new { controller = "CustomerDetails", action = "Search" }
            //);

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}",
                defaults: new { controller = "Login", action = "Index" }
            );

            //routes.MapRoute(
            //    name: "CustomerLeadRoute",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "CustomerLeads", action = "Add", custLeadId = UrlParameter.Optional, custDetailId = UrlParameter.Optional }
            //);

            //routes.MapRoute(
            //    name: "InteractionSearchRoute1",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "CallInteractions", action = "Search", id = "3" }
            //);
        }
    }
}
