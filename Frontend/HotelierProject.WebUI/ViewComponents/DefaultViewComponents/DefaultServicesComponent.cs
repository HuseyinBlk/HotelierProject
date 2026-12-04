using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultServicesComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}