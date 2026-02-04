using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/controller")]

    public class Location2Controller:ControllerBase
    {
        private readonly WorkTasksDbContext _db;
        public Location2Controller(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpGet("items_location2")]
        public async Task<List<LocationItem2Dto>> GetItems()
        {
            return await _db.LocationNames2
                .AsNoTracking()
                .Select(t => new LocationItem2Dto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();
        }
    }
}
