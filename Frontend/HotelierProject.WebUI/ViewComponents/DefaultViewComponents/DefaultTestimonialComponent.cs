using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultTestimonialComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}