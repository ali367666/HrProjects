using Hr.Core.Entities;

namespace HrProject.Entities;

public class Departments:BaseEntity
{
    public string   Name       { get; set; } = null!;
    public DateTime CreateDate { get; set; }= DateTime.Now;
    public bool  ?   IsActive   { get; set; } = true;

    private static int _count;
    public Departments()
    {
        Id=_count++;
    }
    public Departments(DateTime date, string name):this()
    {
         Name       = name;
         CreateDate = date;
    }
}
