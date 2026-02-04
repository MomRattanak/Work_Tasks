using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class WorkDateController
    {
        private readonly WorkTasksDbContext _db;
        public WorkDateController(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpGet("items_workdate")]
        public async Task<List<WorkDateDto>> GetItems()
        {
            return await _db.WorkDates
                .OrderBy(wd => wd.NameDate)
                .Select(wd => new WorkDateDto
                {
                    Id = wd.Id,
                    NameDate = wd.NameDate
                })
                .ToListAsync();
        }
    }
}
