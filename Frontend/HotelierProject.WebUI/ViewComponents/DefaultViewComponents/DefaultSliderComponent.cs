using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultSliderComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}