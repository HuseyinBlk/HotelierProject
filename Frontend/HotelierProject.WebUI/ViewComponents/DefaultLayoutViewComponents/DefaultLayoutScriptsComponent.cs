using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultLayoutViewComponents;

public class DefaultLayoutScriptsComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}