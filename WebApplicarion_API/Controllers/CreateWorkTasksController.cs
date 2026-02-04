using Microsoft.AspNetCore.Mvc;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;
using WebApplicarion_API.Models;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CreateWorkTasksController:ControllerBase
    {
        private readonly WorkTasksDbContext _db;
        public CreateWorkTasksController(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpPost("SaveWorkTask")]
        public async Task<IActionResult> Create(CreateWorkTaskDto workTaskDto)
        {
            var workTask = new CreateWorkTasks
            {
                user_names = workTaskDto.user_names,
                user_department = workTaskDto.user_department,
                user_date = workTaskDto.user_date,
                week_number = workTaskDto.week_number,
                state_day_work = workTaskDto.state_day_work,
                work_type = workTaskDto.work_type,
                problem_type = workTaskDto.problem_type,
                building_name = workTaskDto.building_name,
                location_name = workTaskDto.location_name,
                machine_name = workTaskDto.machine_name,
                machine_number = workTaskDto.machine_number,
                other_location = workTaskDto.other_location,
                work_description = workTaskDto.work_description,
                work_solution = workTaskDto.work_solution,
                solve_time = workTaskDto.solve_time,
                work_state = workTaskDto.work_state,
                insert_date = workTaskDto.insert_date
            };
            _db.CreateWorkTasks.Add(workTask);
            await  _db.SaveChangesAsync();
            return Ok(new { message = "Work task created successfully", workTask.Id });
        }
    }
}
