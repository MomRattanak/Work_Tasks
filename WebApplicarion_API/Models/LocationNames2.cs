using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("location_name_2")]
    public class LocationNames2
    {
        [Key]
        [Column("ln_id")]
        public int Id { get; set; }

        [Column("ln_location_name_2")]
        public string Name { get; set; } = string.Empty;

    }
}
