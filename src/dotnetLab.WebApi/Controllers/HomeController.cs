using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;

namespace dotnetLab.WebApi.Controllers;

/// <summary>
/// index
/// </summary>
[SuppressMessage("Architecture", "APDDD1004", Justification = "首頁使用 MVC 慣例路由重新導向 Swagger。")]
public class HomeController : Controller
{
    // GET
    /// <summary>
    /// Index Page (default redirect to swagger)
    /// </summary>
    /// <returns></returns>
    public IActionResult Index()
    {
        return this.Redirect("swagger");
    }
}