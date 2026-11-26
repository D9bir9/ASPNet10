using ControllerExample.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControllerExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("home")]
        [Route("/")]
        public ContentResult Index()
        {

            return Content("<h1>Welcome<h1> <h2>Hello from Index</h2>", "text/html");
            // return Content("Hello from Index", "text/plain");
            // return new ContentResult() { Content = "Hello from Index",
            // ContentType = "text/plain"};
        }

        [Route("person")]
        public JsonResult Person()
        {
            Person person = new Person()
            {
                Id = Guid.NewGuid(),
                FirstName = "James",
                LastName = "Smith",
                Age = 25
            };
            return new JsonResult(person);
            //return "{\"Key\":\"Value\"}";
        }

        [Route("contact-us/{mobile:regex(^\\d{{10}}$)}")]
        public string Contact()
        {
            return "Hello world Contact";
        }

    }
}