using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class LocationController
    {

        private readonly WorkTasksDbContext _db;
        public LocationController(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpGet("items_locations")]
        public async Task<List<LocationItemDto>> GetItems()
        {
            return await _db.LocationNames
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new LocationItemDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();
        }
    }
}
