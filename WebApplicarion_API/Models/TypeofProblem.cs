using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{
    [Table("type_of_problem")]
    public class TypeofProblem
    {
        [Key]
        [Column("tp_id")]
        public int Id { get; set; }

        [Column("tp_type_problem")]
        public string Name { get; set; } = string.Empty;
    }
}
