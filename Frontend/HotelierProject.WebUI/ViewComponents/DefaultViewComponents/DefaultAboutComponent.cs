using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultAboutComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
    
}