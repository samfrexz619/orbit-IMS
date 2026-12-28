using Microsoft.AspNetCore.Mvc;


namespace OrbitIMS.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class HealthController : ControllerBase
  {
    [HttpGet]
    public IActionResult Get()
    {
      return Ok(new
      {
        status = "Healthy",
        application = "OrbitIMS API"
      });
    }
  }
}

/*
to start the server
dotnet run --project OrbitIMS.API --launch-profile https
dotnet run --project OrbitIMS.API 
######
dotnet dev-certs https --trust: This creates/trusts the local development HTTPS certificate so your browser can establish a trusted HTTPS connection.
*/