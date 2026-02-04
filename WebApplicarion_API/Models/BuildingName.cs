using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("building_name")]
    public class BuildingName
    {
        [Key]
        [Column("b_id")]
        public int Id { get; set; }

        [Column("b_building_name")]
        public string Name { get; set; } = string.Empty;
    }
}
