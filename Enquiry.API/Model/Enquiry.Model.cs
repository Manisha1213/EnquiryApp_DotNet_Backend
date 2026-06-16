using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Enquiry.API.Model
{
  [Table("Enquiry")]
  public class EnquiryModel
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("enquiryId")]
    public int enquiryId { get; set; }

    [Column("enquiryTypeId")]
    public int? enquiryTypeId { get; set; }

    [Column("enquiryStatusId")]
    public int? enquiryStatusId { get; set; }

    [Column("customerName")]
    public string? customerName { get; set; }

    [Column("mobileNo")]
    public string? mobileNumber { get; set; }

    [Column("email")]
    public string? email { get; set; }

    [Column("message")]
    public string? message { get; set; }

    [Column("createdDate")]
    public DateTime? createdDate { get; set; } = DateTime.Now; 

    [Column("resolution")]
    public string? resolution { get; set; }
  }
}

