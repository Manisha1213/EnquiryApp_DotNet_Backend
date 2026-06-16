using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Enquiry.API.Model;

namespace Enquiry.API.Controller
{
  [Route("api/[controller]")]
  [ApiController]
  public class EnquiryMasterController : ControllerBase
  {
    private readonly EnquiryDbContext _context;

    public EnquiryMasterController(EnquiryDbContext context)
    {
      _context = context;
    }

    [HttpGet("GetAllEnquiry")]
    public IActionResult GetAllEnquiry()
    {
      try
      {
        var list = _context.EnquiryModels.ToList();
        return Ok(list);
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"Database Error: {ex.Message}");
      }
    }

    
    [HttpPost("CreateNewEnquiry")]
    public IActionResult AddNewEnquiry([FromBody] EnquiryModel obj)
    {
      if (obj == null)
      {
        return BadRequest("Data is null");
      }

      try
      {
 
        if (obj.enquiryTypeId == null || obj.enquiryTypeId == 0)
        {
          obj.enquiryTypeId = 1;
        }

        if (obj.enquiryStatusId == null || obj.enquiryStatusId == 0)
        {
          obj.enquiryStatusId = 1;
        }

        if (obj.createdDate == null)
        {
          obj.createdDate = DateTime.Now;
        }

        _context.EnquiryModels.Add(obj);
        _context.SaveChanges(); 

        return Ok(new { message = "Enquiry Submitted Successfully!", data = obj });
      }
      catch (Exception ex)
      {
        
        return StatusCode(500, new { message = "DB Insert Failed", error = ex.InnerException?.Message ?? ex.Message });
      }
    }

    
    [HttpPost("UpdateEnquiry")]
    public IActionResult UpdateEnquiry([FromBody] EnquiryModel obj)
    {
      try
      {
        var record = _context.EnquiryModels.SingleOrDefault(x => x.enquiryId == obj.enquiryId);
        if (record != null)
        {
          record.enquiryTypeId = obj.enquiryTypeId;
          record.enquiryStatusId = obj.enquiryStatusId;
          record.customerName = obj.customerName;
          record.mobileNumber = obj.mobileNumber;
          record.email = obj.email;
          record.message = obj.message;
          record.resolution = obj.resolution;

          _context.SaveChanges();
          return Ok(record);
        }
        return NotFound("Record not found");
      }
      catch (Exception ex)
      {
        return StatusCode(500, ex.Message);
      }
    }
  }
}
