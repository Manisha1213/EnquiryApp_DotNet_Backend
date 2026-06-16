using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Enquiry.API.Model;

namespace Enquiry.API.Controller
{
  [ApiController]
  [Route("[controller]")]
  public class WeatherForecastController : ControllerBase
  {
    private readonly EnquiryDbContext _context;

    public WeatherForecastController(EnquiryDbContext context)
    {
      _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
      var data = _context.EnquiryModels.ToList();
      return Ok(data);
    }
  }
}
