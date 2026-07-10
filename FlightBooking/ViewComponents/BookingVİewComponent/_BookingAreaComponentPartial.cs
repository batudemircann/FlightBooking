using Microsoft.AspNetCore.Mvc;
namespace FlightBooking.ViewComponents.BookingVİewComponent
{
    public class _BookingAreaComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }

}
