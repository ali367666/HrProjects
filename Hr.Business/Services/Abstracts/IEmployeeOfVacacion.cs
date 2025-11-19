using Hr.Business.DTos.EmployeeofVacacionDTO;
using Hr.Core.Entities;

namespace Hr.Business.Services.Abstracts;

public interface IEmployeeOfVacacion
{
    void Create(CreateEmpOfVacDTO dto);
    void Update(int id, UpdateEmpOfVacDTO dto);
    void Delete(int id);
    List<EmployeesOfVacation> GetAll();
    EmployeesOfVacation GetById(int id);
    EmployeesOfVacation GetByName(string name);
}
