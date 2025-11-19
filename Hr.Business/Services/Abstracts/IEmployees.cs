using Hr.Business.DTos.EmployeesDTOS;
using HrProject.Entities;

namespace Hr.Business.Services.Abstracts;

public interface IEmployees
{
    void Create(EmployeesCreateDTO dto);
    void Update(int id,EmployeesCreateDTO dto);
    void Delete(int id);
    List<Empoyees> GetAll();
    Empoyees GetById(int id);
    Empoyees GetByName(string name);
}
