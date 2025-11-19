using Hr.Core.Entities;

namespace HrProject.Entities;

public class Positions:BaseEntity
{
    public string          Name { get; set; } = null!;
    public DateTime? CreateDate { get; set; } =DateTime.Now;
    public string DepartmentName { get; set; } = null!;
    public string DivisionName { get; set; } = null!;


    private static int _count;
    public Positions()
    {
        Id = _count++;
    }
    public Positions(string name,DateTime createdate,string depname,string divname):this()
    {
        Name       = name;
        CreateDate = createdate;
        DepartmentName=depname;
        DivisionName = divname;
    }
}
