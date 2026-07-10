using Microsoft.AspNetCore.Mvc;
namespace FlightBooking.ViewComponents.DefaultViewComponent
{
    public class _DefaultHeaderComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
