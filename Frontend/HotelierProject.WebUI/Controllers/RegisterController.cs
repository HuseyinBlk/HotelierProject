using HotelierProject.WebUI.Models.Auth;
using HotelierProject.WebUI.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.Controllers;

public class RegisterController(IAuthApiService authApiService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await authApiService.RegisterAsync(model);

        if (!result.IsSuccess)
        {
            result.AddToModelState(ModelState);
            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
            }
            return View(model);
        }

        return RedirectToAction("Index", "Login");
    }
}