
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Models;
using Microsoft.AspNetCore.Mvc;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
 
    public class WorkTasksController : ControllerBase
    {
        private readonly WorkTasksDbContext _db;
        public WorkTasksController(WorkTasksDbContext db)
        {
            _db = db;
        }



        [HttpGet("items_building")]
        public async Task<List<BuildingItemDto>> GetItems()
        {
            return await _db.BuildingNames
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new BuildingItemDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();

        }



    }
}
