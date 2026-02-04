using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("state_of_work")]
    public class Stateofwork
    {
        [Key]
        [Column("sw_id")]
        public int Id { get; set; }

        [Column("sw_state_of_work")]
        public string Name { get; set; } = string.Empty;
    }
}
