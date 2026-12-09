using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace GomixBakery.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebApiController : ControllerBase
{
    protected ActionResult Problem(Error error)
    {
        var type = error.Type;

        var statusCode = type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            detail: error.Description,
            statusCode: statusCode);
    }
}