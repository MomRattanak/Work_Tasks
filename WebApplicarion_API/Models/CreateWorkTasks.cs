using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicarion_API.Models
{

    [Table("work_activity")]
    public class CreateWorkTasks
    {
        [Key]
        [Column("w_id")]
        public int Id { get; set; }

        [Column("user_names")]
        public string user_names { get; set; }

        [Column("user_department")]
        public string user_department { get; set; }

        [Column("user_date")]
        public DateOnly user_date { get; set; }

        [Column("week_number")]
        public int week_number { get; set; }

        [Column("state_day_work")]
        public string state_day_work { get; set; }

        [Column("work_type")]
        public string work_type { get; set; }

        [Column("problem_type")]
        public string problem_type { get; set; }

        [Column("building_name")]
        public string building_name { get; set; }

        [Column("location_name")]
        public string location_name { get; set; }

        [Column("machine_name")]
        public string machine_name { get; set; }

        [Column("machine_number")]
        public string machine_number { get; set; }

        [Column("other_location")]
        public string other_location { get; set; }

        [Column("work_description")]
        public string work_description { get; set; }

        [Column("work_solution")]
        public string work_solution { get; set; }

        [Column("solve_time")]
        public float solve_time { get; set; }

        [Column("work_state")]
        public string work_state { get; set; }

        [Column("insert_date")]
        public DateTime insert_date { get; set; }
    }
}
