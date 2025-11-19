namespace Hr.Core.Entities;

public class Vacacion:BaseEntity
{
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }=true;
    public DateTime CreateDate { get; set; }=DateTime.Now;
    private static int _count;
    public Vacacion()
    {
        Id = _count++;

    }
    public Vacacion(string name):this()
    {
         Name = name;
    }
}
