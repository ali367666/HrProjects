namespace Hr.Core.Entities;

public class EmployeesOfVacation:BaseEntity
{

    public string EmployerName { get; set; } = null!;
    public string ?VacacionName {  get; set; }=null!;
    public string ?PositionName { get; set; } = null!;
    public DateTime  StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int DaysOfVacacion {  get; set; }

    private static int _count;
    public EmployeesOfVacation()
    {
        Id = _count++;
    }
    public EmployeesOfVacation(string empname,string vacacname,string positionname,DateTime startdate,DateTime enddate):this()
    {
        EmployerName = empname;
        VacacionName = vacacname;
        PositionName = positionname;
        StartDate=startdate;
        EndDate=enddate;
    }

}
