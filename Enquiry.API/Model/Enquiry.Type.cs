using
  System.ComponentModel.DataAnnotations;
using
  System.ComponentModel.DataAnnotations.Schema;

namespace Enquiry.API.Model
{
    public class EnquiryType
    {

        [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("typeId")]
        public int typeId { get; set; }
    [Column("typeName")]
        public string typeName { get; set; } = string.Empty;
    }
}
