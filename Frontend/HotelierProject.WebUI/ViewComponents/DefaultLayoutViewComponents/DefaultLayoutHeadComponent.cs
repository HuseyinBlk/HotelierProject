using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultLayoutViewComponents;

public class DefaultLayoutHeadComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
    
}