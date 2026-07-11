using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.ViewComponents
{
    public class _AdminSidebarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
