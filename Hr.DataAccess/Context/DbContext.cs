using Hr.Core.Entities;
using HrProject.Entities;
using System.Collections.Generic;

using Hr.Core.Entities;

namespace Hr.DataAccess.Context;

public class DbContext
{
    public List<Empoyees> Empoyees { get; set; }
    public List<Departments> Departments { get; set; }
    public List<Divisions> Divisions { get; set; }

    public List<Positions> Positions { get; set; }
    public List<Personels> Personels { get; set; }
    public List<EmployeesOfVacation> EmployeesOfVacations { get; set; }
    public List<Vacacion> Vacacions { get; set; }

    public DbContext()
    {
        Empoyees = new List<Empoyees>();
        Departments = new List<Departments>();
        Divisions = new List<Divisions>();
        Positions = new List<Positions>();
        Personels = new List<Personels>();
        Vacacions = new List<Vacacion>();
        EmployeesOfVacations = new List<EmployeesOfVacation>();

    }
  
}
