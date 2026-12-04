using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultLayoutViewComponents;

public class DefaultLayoutNewsletterComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
    
}