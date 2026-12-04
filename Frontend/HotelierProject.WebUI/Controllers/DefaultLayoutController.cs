using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.Controllers;

public class DefaultLayoutController : Controller
{
    // GET
    public IActionResult Layout()
    {
        return View();
    }
}