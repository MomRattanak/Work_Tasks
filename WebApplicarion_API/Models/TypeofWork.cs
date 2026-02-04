using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("type_of_work")]
    public class TypeofWork
    {

        [Key]
        [Column("t_id")]
        public int Id { get; set; }

        [Column("t_type_work")]
        public string Name { get; set; } = string.Empty;
    }
}
