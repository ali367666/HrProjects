using Hr.Business.DTos.EmployeeofVacacionDTO;
using Hr.Business.Exceptions;
using Hr.Business.Services.Abstracts;
using Hr.Core.Entities;
using Hr.DataAccess.Context;
using HrProject.Entities;
using System.Xml.Linq;

namespace Hr.Business.Services.Impelementation;

public class EmployeeOfVacacionService : IEmployeeOfVacacion
{
    private DbContext _dbContext;
    public EmployeeOfVacacionService(DbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public void Create(CreateEmpOfVacDTO dto)
    {
        if(string.IsNullOrEmpty(dto.EmployerName)|| string.IsNullOrEmpty(dto.VacacionName)|| string.IsNullOrEmpty(dto.PositionName)|| string.IsNullOrEmpty(dto.EmployerName))
        {
            throw new ArgumentNullException("Not null this parametrs");
        }
        EmployeesOfVacation vacation=_dbContext.EmployeesOfVacations.Find(c=>c.StartDate>=dto.StartDate&& c.StartDate<=dto.EndDate && c.EmployerName==dto.EmployerName || c.EndDate>=dto.StartDate && c.EndDate<=dto.EndDate && c.EmployerName == dto.EmployerName);
        if (vacation is not null)
        {
            throw new ArgumentException("This date have a last vacacion ");
        }
        if (dto.StartDate >= dto.EndDate)
        {
            throw new ArgumentException("Start date never be bigger than EndDate");
        }
        Empoyees empoyees=_dbContext.Empoyees.Find(c=>c.Name.Trim().ToLower()==dto.EmployerName.Trim().ToLower());
        if(empoyees is null)
        {
            throw new NotFoundException($"This {dto.EmployerName} employeers dont found in the Employeers list");
        }
        Positions positions = _dbContext.Positions.Find(c => c.Name.Trim().ToLower() == dto.PositionName.Trim().ToLower());
        if(positions is null)
        {
            throw new NotFoundException($"This position {dto.PositionName} dont found in the positions list");
        }
        var days = (dto.EndDate.Date - dto.StartDate.Date).Days+1;
        if (days > 30)
        {
            throw new Exception("30 gündən artıq məzuniyyət verilə bilməz!");
        }
        EmployeesOfVacation ofVacation = new EmployeesOfVacation()
        {
            EmployerName = dto.EmployerName,
            VacacionName=dto.VacacionName,
            PositionName = dto.PositionName,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            DaysOfVacacion=days,
                        
        };
        _dbContext.EmployeesOfVacations.Add(ofVacation);
    }
    public void Delete(int id)
    {
        EmployeesOfVacation vacation = _dbContext.EmployeesOfVacations.Find(c => c.Id == id);
        if(vacation is null)
        {
            throw new NotFoundException($"Not found this {id}");
        }
        _dbContext.EmployeesOfVacations.Remove(vacation);
    }
    public List<EmployeesOfVacation> GetAll()
    {
        List<EmployeesOfVacation> empOfVacDTOs=new List<EmployeesOfVacation>();
        empOfVacDTOs = _dbContext.EmployeesOfVacations;
        if(empOfVacDTOs is null)
        {
            throw new NotFoundException("Not found");
        }
        return empOfVacDTOs;

    }
    public EmployeesOfVacation GetById(int id)
    {
        EmployeesOfVacation employeesOf = _dbContext.EmployeesOfVacations.Find(c => c.Id == id);
        if(employeesOf is null)
        {
            throw new NotFoundException($"Not found this {id}");
        }
        return employeesOf;
    }
    public EmployeesOfVacation GetByName(string name)
    {
        EmployeesOfVacation employeesOf=_dbContext.EmployeesOfVacations.Find(c=>c.EmployerName.Trim().ToLower() == name.Trim().ToLower());
        if(employeesOf is null)
        {
            throw new NotFoundException($"Not found this {name}");
        }
        return employeesOf;
    }
    public void Update(int id, UpdateEmpOfVacDTO dto)
    {
        EmployeesOfVacation emp = _dbContext.EmployeesOfVacations.Find(c => c.Id == id);
        if (emp is null)
        {
            throw new NotFoundException($"Not found this {id} in the positions ");
        }
        if (dto.EmployerName is null)
        {
            throw new ArgumentNullException("Position Name not be Null");
        }
        if (!string.IsNullOrWhiteSpace(dto.EmployerName))
        {
            Empoyees? empoyees = _dbContext.Empoyees
                .FirstOrDefault(d => d.Name.Trim().ToLower() == dto.EmployerName.Trim().ToLower());

            if (empoyees is null)
                throw new NotFoundException($"Department '{dto.EmployerName}' not found");

            emp.EmployerName = empoyees.Name;
        }

        if (!string.IsNullOrWhiteSpace(dto.VacacionName))
        {
            Vacacion? vacacion = _dbContext.Vacacions.FirstOrDefault(d => d.Name.Trim().ToLower() == dto.VacacionName.Trim().ToLower());

            if (vacacion is null)
                throw new NotFoundException($"Department '{dto.VacacionName}' not found");

            emp.VacacionName =vacacion.Name;
        }

        if (!string.IsNullOrWhiteSpace(dto.PositionName))
        {
            Positions? positions = _dbContext.Positions.FirstOrDefault(d => d.Name.Trim().ToLower() == dto.PositionName.Trim().ToLower());

            if (positions is null)
                throw new NotFoundException($"Division '{dto.PositionName}' not found");

            emp.PositionName = positions.Name;
        }
    }
}
