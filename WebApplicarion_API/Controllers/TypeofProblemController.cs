using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Data;
using WebApplicarion_API.Dtos;

namespace WebApplicarion_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TypeofProblemController:ControllerBase
    {
        private readonly WorkTasksDbContext _db;
        public TypeofProblemController(WorkTasksDbContext db)
        {
            _db = db;
        }

        [HttpGet("items_typeofproblem")]
        public async Task<List<TypeofProblemDto>> GetItems()
        {
            return await _db.TypeofProblems
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new TypeofProblemDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();
        }
    }
}
