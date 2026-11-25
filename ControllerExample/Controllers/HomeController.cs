using System.Diagnostics.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ControllerExample.Controllers
{
    public class HomeController
    {
        [Route("home")]
        [Route("/")]
        public string Index()
        {
            return "Hello world Index";
        }

        [Route("about")]
        public string About()
        {
            return "Hello world About";
        }

        [Route("contact-us")]
        public string Contact()
        {
            return "Hello world Contact";
        }

    }
}