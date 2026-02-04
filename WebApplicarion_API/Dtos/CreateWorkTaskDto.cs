namespace WebApplicarion_API.Dtos
{
    public class CreateWorkTaskDto
    {
        public int Id { get; set; }
      public string user_names { get; set; }
      public string user_department { get; set; }
      public DateOnly user_date { get; set; }
      public int week_number { get; set; }
      public string state_day_work { get; set; }
      public string work_type { get; set; }
      public string problem_type { get; set; }
      public string building_name { get; set; }
      public string location_name { get; set; }
      public string machine_name { get; set; }
      public string machine_number { get; set; }
      public string other_location { get; set; }
      public string work_description { get; set; }
      public string work_solution { get; set; }
      public float solve_time { get; set; }
      public string work_state { get; set; }
      public DateTime insert_date { get; set; }
    }
}
