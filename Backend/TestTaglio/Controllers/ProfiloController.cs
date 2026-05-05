using Microsoft.AspNetCore.Mvc;
using Test_Service;

namespace TestTaglio.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProfiloController(IProfiloService profiloService) : ControllerBase
    {
        private IProfiloService _profileservice = profiloService;

        [HttpGet("Get")]
        public async Task<IActionResult> Get()
        {
            var res = await _profileservice.Get();
            return Ok(res);

        }
    }
}
