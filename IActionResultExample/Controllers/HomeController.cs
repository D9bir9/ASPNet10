using Microsoft.AspNetCore.Mvc;

namespace IActionResultExample.Controllers
{
   public class HomeController : Controller
    {
        [Route("book")]
        public IActionResult Index()
        {
            // Book Id should be supplied
            if (!Request.Query.ContainsKey("bookid"))
            {
                return BadRequest("Book id is not supplied");
            }

            if (String.IsNullOrEmpty(Convert.ToString(Request.Query["bookid"])))
            {
                return BadRequest("Book id can't be null or empty");
            }

            // Book id should be between 1 to 1000
            int bookId = Convert.ToInt32(ControllerContext.HttpContext.Request.Query["bookid"]);

            if (bookId <= 0)
            {
                return BadRequest("Book id can't be less than or equal to zero");
            }
            if (bookId > 1000)
            {
                //return new BadRequestResult();
                return NotFound("Book id can't be greater than 1000");
            }

            // isloggedin should be true
            if (!Convert.ToBoolean(Request.Query["isloggedin"]))
            {
                //return new UnauthorizedResult();
                return Unauthorized("User must be authenticated");
            }

            return File("/example.pdf", "applcation/pdf");
        }
    }
}