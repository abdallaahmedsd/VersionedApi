using Microsoft.AspNetCore.Mvc;

namespace VersionedApi.Controllers.V2
{

    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    public class CustomersController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("This is Customers API v2 with new logic");
    }
}
