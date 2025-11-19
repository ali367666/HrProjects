using Hr.Core.Entities;

namespace HrProject.Entities;

public class Empoyees:BaseEntity
{
    public string   Name      { get; set; } = null!;
    public string?   SurName   { get; set; }
    public string ?  LastName  { get; set; }
    public DateTime BirthDate { get; set; }
    public string   FinCode   { get; set; } = null!;


    private static int _count;
    public Empoyees()
    {
        Id = _count++;
    }
    public Empoyees(string name, DateTime birthdate, string ?surname=null,string ?lastname=null,string fincode=null!):this()
    {
        Name      = name;
        SurName   = surname;
        LastName  = lastname;
        BirthDate = birthdate;
        FinCode   = fincode;

    }
}
