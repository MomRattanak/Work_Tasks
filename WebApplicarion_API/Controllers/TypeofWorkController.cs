using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TypeofWorkController
    {
        private readonly WorkTasksDbContext _db;
        public TypeofWorkController(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpGet("items_typeofwork")]
        public async Task<List<TypeofWorkDto>> GetItems()
        {
            return await _db.TypeofWorks
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new TypeofWorkDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();
        }
    }
}
