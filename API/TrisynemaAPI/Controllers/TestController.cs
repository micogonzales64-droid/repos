
using Microsoft.AspNetCore.Mvc;

namespace TrisynemaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("TRISYNEMA API is working!");
        }
    }
}
