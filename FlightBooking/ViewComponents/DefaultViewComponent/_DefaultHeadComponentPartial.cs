using Microsoft.AspNetCore.Mvc;
namespace FlightBooking.ViewComponents.DefaultViewComponent
{
    public class _DefaultHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
