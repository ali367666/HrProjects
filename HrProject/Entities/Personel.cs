using Hr.Core.Entities;

namespace HrProject.Entities;

public class Personels:BaseEntity
{
    public Empoyees EmpId { get; set; } = null!;
    public Positions     PosId {  get; set; }= null!;
    public DateTime CreateDate {  get; set; }= DateTime.Now;
    public bool IsActive { get; set; } = true;

    private static int _count;
    public Personels()
    {
        Id=_count++;
    }
    public Personels(Empoyees empid,Positions posid,DateTime createdate):this()
    {
        EmpId      = empid;
        PosId      = posid;
        CreateDate = createdate;
    }
}
