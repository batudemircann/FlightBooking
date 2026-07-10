using Microsoft.AspNetCore.Mvc;
namespace FlightBooking.ViewComponents.DefaultViewComponent
{
    public class _DefaultFeatureSectionComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }


    }
}
