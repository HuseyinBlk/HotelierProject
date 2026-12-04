using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultVideoComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}