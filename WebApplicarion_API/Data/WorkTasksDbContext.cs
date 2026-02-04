using Microsoft.EntityFrameworkCore;
using WebApplicarion_API.Dtos;
using WebApplicarion_API.Models;

namespace WebApplicarion_API.Data
{
    public class WorkTasksDbContext:DbContext
    {
        public WorkTasksDbContext(DbContextOptions<WorkTasksDbContext> options) 
            : base(options) { }
        
        public DbSet<BuildingName> BuildingNames => Set<BuildingName>();
        public DbSet<LocationNames> LocationNames => Set<LocationNames>();
        public DbSet<LocationNames2> LocationNames2 => Set<LocationNames2>();
        public DbSet<Stateofwork> Stateofworks => Set<Stateofwork>();
        public DbSet<TypeofProblem> TypeofProblems => Set<TypeofProblem>();
        public DbSet<TypeofWork> TypeofWorks => Set<TypeofWork>();
        public DbSet<WorkDate> WorkDates => Set<WorkDate>();
        public DbSet<CreateWorkTasks> CreateWorkTasks => Set<CreateWorkTasks>();

    }
}

