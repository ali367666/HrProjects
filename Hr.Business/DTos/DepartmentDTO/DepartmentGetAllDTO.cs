namespace Hr.Business.DTos.DepartmentDTO;

public class DepartmentGetAllDTO
{
    public string Name { get; set; } = null!;
    public DateTime CreateDate { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;
}
