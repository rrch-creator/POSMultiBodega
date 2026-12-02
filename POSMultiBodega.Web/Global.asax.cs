using System;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;

namespace POSMultiBodega.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            App_Start.FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            App_Start.RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            var cookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null)
                return;
            try
            {
                var t = FormsAuthentication.Decrypt(cookie.Value);
                if (t == null || t.Expired)
                    return;
                var principal = new GenericPrincipal(new FormsIdentity(t), (t.UserData ?? "").Split(','));
                HttpContext.Current.User = principal;
                System.Threading.Thread.CurrentPrincipal = principal;
            }
            catch
            {
            }
        }
    }
}
