using System.Security.Cryptography;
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
            return Json(person);
            //return new JsonResult(person);
            //return "{\"Key\":\"Value\"}";
        }

        //VirtualFileResult                                         PhysicalFileResult
        // - Represents a file within the WebRoot                       - Represents a file that is not
        //   ('wwwroot' by default) folder.                               necessarily part of the project folder.
        // - Used when the file is present in the                       - Used when the file is present outside 
        //   Webroot folder.                                              the webroot folder.

        // return new VirtualFileResult("file                       return new PhysicalFileResult("file
        // relative path", "content type");                         absolute path", "content type")
        //              or                                                        or
        // return File("file relative path",                        return PhysicalFile("file absolute
        // "content type");                                         path", "content type");
        [Route("file-download")]
        public VirtualFileResult FileDownload()
        {
                        
            return File("/1mb.pdf", "application/pdf");
            // return new VirtualFileResult("/1mb.pdf", "application/pdf");
        }

        [Route("file-download2")]
        public PhysicalFileResult FileDownload2()
        {
            return PhysicalFile("/home/dabi/Desktop/ASPNet10/StaticFiles/myroot/600-kb.jpg", "image/jpeg");
            // return new PhysicalFileResult("/home/dabi/Desktop/ASPNet10/StaticFiles/myroot/600-kb.jpg", "image/jpeg");
        }

        // FileContentResult
        // - Represents a file from the byte[].
        // - Used when a part of the file or byte[] from another data source has to be sent as response.
        // return new FileContentResult(byte_array, "content type");
        // or
        // return File(byte_array, "content-type");

        [Route("file-download3")]
        public IActionResult FileDownload3()
        {
            byte[] bytes = System.IO.File.ReadAllBytes("/home/dabi/Desktop/ASPNet10/StaticFiles/myroot/600-kb.jpg");
            //return new FileContentResult(bytes, "image/jpeg");`   
            return File(bytes, "image/jpeg");
        }

        // IActionResult
        // It is the parent interface for all action result classes such as Content Result,
        // JsonResult, RedirectionResult, StatusCodeResult, ViewResult etc.

        // By mentioning the return type as IActionResult, you can return either of the subtypes of IActionResult

    }
}