using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Enquiry.API.Model
{
  [Table("Enquiry.status")]
public class EnquiryStatus
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("statusId")] 
    public int statusId { get; set; }

    [Column("status")]
    public string status { get; set; } = string.Empty;
  }
}

