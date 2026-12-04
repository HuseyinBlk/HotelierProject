using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultOurRoomsComponent: ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}