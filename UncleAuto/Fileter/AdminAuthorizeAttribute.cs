using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UncleAuto.Fileter
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["AdminId"] == null)
            {
                filterContext.Result = new RedirectResult("/Admin/Login");
            }

            base.OnActionExecuting(filterContext);
        }
    }
}