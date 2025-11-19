namespace Hr.Business.DTos.EmployeeofVacacionDTO;

public class GetAllEmpOfVacDTO
{
    public string EmployerName { get; set; } = null!;
    public string VacacionName { get; set; } = null!;
    public string PositionName { get; set; } = null!;
    public DateTime? StartDate { get; set; } = null!;
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int Days { get; set; }
}
