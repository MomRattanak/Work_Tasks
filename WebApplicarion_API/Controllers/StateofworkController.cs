using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/controller")]

    public class StateofworkController:ControllerBase
    {
        private readonly WorkTasksDbContext _db;
        public StateofworkController(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpGet("items_stateofwork")]
        public async Task<List<StateofworkDto>> GetItems()
        {
            return await _db.Stateofworks
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new StateofworkDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();
        }
    }
}
