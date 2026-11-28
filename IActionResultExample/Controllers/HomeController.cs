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

        // StatusCodeResult                                     UnauthorizedResult
        // - Represents response with the                       - Represent response with HTTP status code '401 Unauthorized'.
        //   specified status code.                             - Used when the user is unauthorized (not signed in).
        // - Used when you would like to send a 
        //   specific HTTP status code as response.
        // return new StatusCodeResult(status_code);            return new UnauthorizedResult();
        //                  or                                              or
        // return StatusCode(status_code);                      return Unauthorized();


        // BadRequestResult                                     NotFoundResult
        // - Represents response with HTTP status code          - Represents response with HTTP status code '404 Not Found'.
        // '400 Bad Request'.
        // - Used when the request values are invalid           - Used when the request information is not available at server
        // (validation error).
        //return new BadRequestResult();                        return new NotFoundResult();
        // or                                                       or
        // return BadRequest();                                 return NotFound();
    }
}