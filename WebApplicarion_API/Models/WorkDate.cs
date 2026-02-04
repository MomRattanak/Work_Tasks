using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("state_of_work_date")]
    public class WorkDate
    {
        [Key]
        [Column("s_id")]
        public int Id { get; set; }

        [Column("s_state_date")]
        public string NameDate { get; set; } = string.Empty;
    }
}
