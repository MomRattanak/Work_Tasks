using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("location_name")]
    public class LocationNames
    {
        [Key]
        [Column("l_id")]
        public int Id { get; set; }

        [Column("l_location_name")]
        public string Name { get; set; } = string.Empty;
    }
}
