using Hr.Core.Entities;

namespace HrProject.Entities;

public class Divisions:BaseEntity
{
    public string      Name         { get; set; } = null!;
    public string DepartmentName { get; set; } = null!;
    public DateTime ?  CreateDate   { get; set; } = null!;
    public bool        IsActive     { get; set; } = true;

    private static int _count;
    public Divisions()
    {
         Id=_count++;
    }

    public Divisions(string name,string depname,DateTime createDate):this()
    {
        Name         = name;
        DepartmentName = depname;
        CreateDate   = createDate;
    }
}
