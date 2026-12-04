using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultReservationComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}