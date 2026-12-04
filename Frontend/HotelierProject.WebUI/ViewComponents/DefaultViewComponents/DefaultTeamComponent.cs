using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebUI.ViewComponents.DefaultViewComponents;

public class DefaultTeamComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}