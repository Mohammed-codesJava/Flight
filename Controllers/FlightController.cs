using Microsoft.AspNetCore.Mvc;
using Flight.Models;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private FlightContext context { get; set; }

        public FlightController(FlightContext ctx) => context = ctx;

        private List<string> GetCities()
        {
            return new List<string>
            {
                "Chicago",
                "New York",
                "Dubai",
                "London",
                "Hong Kong",
                "San Francisco",
                "Los Angeles",
                "Miami",
                "Boston",
                "Seattle"
            };
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.Cities = GetCities();
            return View("Edit", new Models.Flight());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            ViewBag.Cities = GetCities();
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        [HttpPost]
        public IActionResult Edit(Models.Flight flight)
        {
            if (ModelState.IsValid)
            {
                if (flight.FlightId == 0)
                    context.Flights.Add(flight);
                else
                    context.Flights.Update(flight);
                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Action = (flight.FlightId == 0) ? "Add" : "Edit";
                ViewBag.Cities = GetCities();
                return View(flight);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        [HttpPost]
        public IActionResult Delete(Models.Flight flight)
        {
            context.Flights.Remove(flight);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}
