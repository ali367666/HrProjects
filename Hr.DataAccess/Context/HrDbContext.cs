using Hr.Core.Entities;
using HrProject.Entities;
using Microsoft.EntityFrameworkCore;


namespace Hr.DataAccess.Context
{
  
        public class HrDbContext : Microsoft.EntityFrameworkCore.DbContext
        {
            public HrDbContext(DbContextOptions<HrDbContext> options)
                : base(options) { }

            public DbSet<Empoyees> Employees { get; set; }
            public DbSet<Departments> Departments { get; set; }
            public DbSet<Divisions> Divisions { get; set; }
            public DbSet<Positions> Positions { get; set; }
            public DbSet<Personels> Personels { get; set; }
            public DbSet<EmployeesOfVacation> EmployeesOfVacations { get; set; }
            public DbSet<Vacacion> Vacacions { get; set; }
        }
    }

