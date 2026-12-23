using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;

namespace RAFIQ.APIs.Controllers
{
    [Route("errors/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : ControllerBase
    {
        public ActionResult Error(int code)
        {
            switch (code)
            {
                case 404:
                    return NotFound(new ApiResponse(code));
                case 401:
                    return Unauthorized(new ApiResponse(code));
                default:
                    return BadRequest(new ApiResponse(code));
            }
        }
    }
}
