using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultLayoutViewComponents;

public class DefaultLayoutSpinnerComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
    
}