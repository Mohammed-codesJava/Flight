using Microsoft.AspNetCore.Mvc;
using Flight.Models;

namespace Flight.Controllers
{
    public class HomeController : Controller
    {
        private FlightContext context { get; set; }

        public HomeController(FlightContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var flights = context.Flights.OrderBy(f => f.FlightNumber).ToList();
            return View(flights);
        }
    }
}
