using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.ViewComponents
{
    public class _AdminHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
