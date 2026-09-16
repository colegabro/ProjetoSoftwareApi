using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("/")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { status = "up", api = "TaskFlowApi" });
        }
    }
}
