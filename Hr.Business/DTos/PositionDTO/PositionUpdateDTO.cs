using HrProject.Entities;

namespace Hr.Business.DTos.PositionDTO;

public class PositionUpdateDTO
{

    public string Name { get; set; } = null!;
    public string?DepartmentName { get; set; }= null!;
    public string? DivisionName { get; set; }=null!;
}
