using HotelierProject.WebUI.Models.Auth;
using HotelierProject.WebUI.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.Controllers;

public class LoginController(IAuthApiService authApiService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (result, token) = await authApiService.LoginAsync(model);

        if (!result.IsSuccess)
        {
            result.AddToModelState(ModelState);
            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
            }
            return View(model);
        }

        Response.Cookies.Append("hotelier_jwt_token", token!, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(120)
        });

        return RedirectToAction("Index", "Staff", new { area = "Admin" });
    }
}