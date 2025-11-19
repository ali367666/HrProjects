
using Hr.Business.DTos.DepartmentDTO;
using Hr.Business.DTos.EmployeeofVacacionDTO;
using Hr.Business.DTos.EmployeesDTOS;
using Hr.Business.DTos.VacacionDTOs;
using Hr.Business.Services.Abstracts;
using Hr.Business.Services.Impelementation;
using Hr.Core.Entities;
using Hr.DataAccess.Context;
using HrProject.Entities;
using System.Collections;

Console.WriteLine("HR Project");

DbContext hrDb = new DbContext();
IVacacionService vacacion=new VacacionService(hrDb);
IEmployeeOfVacacion employee=new EmployeeOfVacacionService(hrDb);
IPositions positions=new PositionsService(hrDb);
IDepartmentService department=new DepartmentService(hrDb);
IDivisionService division=new DivisionService(hrDb);
IEmployees employees=new EmployeeService(hrDb);

employees.Create(new EmployeesCreateDTO
{
    Name = "Ali",
    SurName = "Ahmadov",
    LastName = "Nasimi",
    BirthDate = new DateTime(2000, 10, 10),
    FinCode = "6XSDSD"
});
employees.Create(new EmployeesCreateDTO
{
    Name = "Veli",
    SurName = "Ahmadov",
    LastName = "Nasimi",
    BirthDate = new DateTime(2000, 10, 10),
    FinCode = "6XSDSZ"
});
department.Create("IT");
division.Create("BP", "IT");

positions.Create("ERP","IT","BP");
vacacion.Create("Illik mezuniyyet");
vacacion.Create("Illik fnjdnf");
vacacion.Create("Illik mezudknfkdyyet");
employee.Create(new CreateEmpOfVacDTO
{
    EmployerName = "Ali",
    VacacionName = "Illik mezuniyyet",
    PositionName = "ERP",
    StartDate = DateTime.Now.Date,
    EndDate = new DateTime(2025, 11, 15)
});
employee.Create(new CreateEmpOfVacDTO
{
    EmployerName = "Ali",
    VacacionName = "Illik mezuniyyet",
    PositionName = "ERP",
    StartDate = new DateTime(2025, 11, 16),
    EndDate = new DateTime(2025, 12, 18)
});
employee.Update(1, new UpdateEmpOfVacDTO
{
    EmployerName = "Veli",
    //PositionName="ERP",
    //VacacionName= "Illik mezuniyyet"
});



List<EmployeesOfVacation> employeeOfs = employee.GetAll();
foreach(var list in employeeOfs)
{
    Console.WriteLine($"{list.Id}-{list.EmployerName}-{list.VacacionName}-{list.PositionName}-{list.StartDate}-{list.EndDate}-{list.DaysOfVacacion}");
}

//vacacion.Update(0, new UpdateVacasionDTO
//{
//    Name = "Illik fnjdnf4",
//    IsActive = false,
//});
//List<Vacacion> vacacions = vacacion.GetAll();
//foreach (var item in vacacions)
//{
//    Console.WriteLine($"{item.Id}-{item.Name}-{item.IsActive}");
//}


//List<Vacacion> vacacions=vacacion.GetAll();
//Vacacion vacacion1 = vacacion.GetById(2);

//    Console.WriteLine($"{vacacion1.Id}-{vacacion1.Name}-{vacacion1.IsActive}");

//IDepartmentService departmentService = new DepartmentService(hrDb);
////IDivisionService divisionService=new DivisionService(hrDb);
////IEmployees employees=new EmployeeService(hrDb);s
////IPositions positions=new PositionsService(hrDb);

//departmentService.Create("Maliyye");
//departmentService.Create("IT");
//departmentService.Create("HR");


////departmentService.Delete(1,"IT");
////departmentService.Update(2, "Aqrar",true);
//List<Departments> departments = departmentService.GetAll();
//foreach (Departments department in departments)
//{
//    Console.WriteLine(department.Id);
//    Console.WriteLine(department.Name);
//    Console.WriteLine(department.CreateDate);
//}
//Departments departments1= departmentService.GetById(2);
//Console.WriteLine(departments1.Name);
//Departments departments2 = departmentService.GetByName("Maliyye");
//Console.WriteLine(departments2.Name);

//divisionService.Create("Biznes Analitika", "IT");
//List<Divisions> divisions = divisionService.GetAll();
//foreach(Divisions division in divisions)
//{
//    Console.WriteLine(division.Name);
//    Console.WriteLine(division.DepartmentName);
//}

//employees.Create(new EmployeesCreateDTO
//{
//    Name = "Ali",
//    SurName = "Ahmadov",
//    LastName = "Nasimi",
//    BirthDate = new DateTime(2000, 10, 10),
//    FinCode = "6XSDSD"
//});
//employees.Create(new EmployeesCreateDTO
//{
//    Name = "Veli",
//    SurName = "Ahmadov",
//    LastName = "Nasimi",
//    BirthDate = new DateTime(2000, 10, 10),
//    FinCode = "6XSDSZ"
//});
////employees.Delete(1);
//employees.Update(1,new EmployeesCreateDTO
//{
//    Name="Ahmed" 
//});
//List<Empoyees> employeesList = employees.GetAll();
//foreach (var emp in employeesList)
//{
//    Console.WriteLine($"{emp.Id} {emp.Name} {emp.SurName} {emp.LastName} - {emp.BirthDate.ToShortDateString()} - {emp.FinCode}");
//}

//Empoyees emp1=employees.GetById(1);
//Console.WriteLine(emp1.Name);

//positions.Create("ERP mutexessis","Maliyye","Biznes Analitika");
//positions.Update(0, new Hr.Business.DTos.PositionDTO.PositionUpdateDTO
//{
//    Name="Biznes ANalitik",
//    DepartmentName="IT1"
//});
//List<Positions> positions1 = positions.GetAll();
//foreach (Positions position in positions1)
//{
//    Console.WriteLine($"{position.Name}-{position.DepartmentName}-{position.DivisionName}");
//}
//HashSet<int> ints = new HashSet<int>();
//ints.Add(1);
//ints.Add(2);
//ints.Add(3);
//ints.Add(1);
//ints.Remove(2);
//ints.Clear();


//foreach (int i in ints)
//{
//    Console.WriteLine(i);
//}
//Console.WriteLine(ints.Contains(1));
//Hashtable table=new Hashtable();
//table.Add(1, "Ali");
//table.Add(2, "Veli");

//Console.WriteLine(table[1]);
//Console.WriteLine(table.ContainsKey(1));
//table.Remove(1);
//Console.WriteLine(table.Count);

//Queue<int> que = new Queue<int>();
//que.Enqueue(1);//Sonuna elava edir meselen 1 sonra 2.... 1 2 3 4 5
//que.Enqueue(2);
//que.Enqueue(3);
//que.Enqueue(4);
//que.Enqueue(5);
////que.Dequeue();//Ilk elave edileni silir 1i sildi
//int a=que.Peek();//Ilk reqemi gosterir yeni daha cox yoxlamaq meqsedi ile istifade olunur
//foreach(int i in que)
//{
//    Console.WriteLine(i);
//}
//if (a == 1)
//{
//    Console.WriteLine("Ilk reqem -1 dir");
//}

//Stack<int> a=new Stack<int>();
//a.Push(1);
//a.Push(2);
//a.Push(3);
//a.Push(4);
//foreach(int i in a)
//{
//    Console.WriteLine(i);
//}