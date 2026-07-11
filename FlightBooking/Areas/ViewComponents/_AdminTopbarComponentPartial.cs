using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.ViewComponents
{
    public class _AdminTopbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
