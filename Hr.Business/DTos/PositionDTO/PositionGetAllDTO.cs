using HrProject.Entities;

namespace Hr.Business.DTos.PositionDTO;

public class PositionGetAllDTO
{
    public string Name { get; set; } = null!;
    public DateTime? CreateDate { get; set; } = null!;
    public string? DepartmentName { get; set; }
    public string? DivisionName { get; set; }
}
