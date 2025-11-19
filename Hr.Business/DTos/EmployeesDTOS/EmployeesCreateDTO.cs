using HrProject.Entities;

namespace Hr.Business.DTos.EmployeesDTOS;

public class EmployeesCreateDTO
{
    public string Name { get; set; } = null!;
    public string? SurName { get; set; }
    public string? LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string FinCode { get; set; } = null!;
    
}
