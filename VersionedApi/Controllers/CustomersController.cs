using Microsoft.AspNetCore.Mvc;

namespace VersionedApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CustomersController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("This is Customers API v1");
    }
}
