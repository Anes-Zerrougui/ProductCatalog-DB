using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProductCatalog.Web.Controllers;

/// <summary>Small per-browser settings, for example whether the sidebar is open or closed.</summary>
[Authorize]
public class PreferencesController : Controller
{
    private const string SidebarCookie = "pc.sidebar";

    // Opens the sidebar if it is closed and closes it if it is open, then returns to the same page.
    [HttpPost]
    public IActionResult ToggleSidebar(string? returnUrl)
    {
        var isCollapsed = Request.Cookies[SidebarCookie] == "collapsed";

        if (isCollapsed)
        {
            Response.Cookies.Delete(SidebarCookie);
        }
        else
        {
            Response.Cookies.Append(SidebarCookie, "collapsed", new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Secure = Request.IsHttps
            });
        }

        // only go back to addresses of this site
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
