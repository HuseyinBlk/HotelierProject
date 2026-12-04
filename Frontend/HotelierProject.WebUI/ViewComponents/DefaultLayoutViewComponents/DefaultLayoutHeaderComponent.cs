using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultLayoutViewComponents;

public class DefaultLayoutHeaderComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
    
}