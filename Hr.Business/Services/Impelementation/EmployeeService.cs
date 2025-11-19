using Hr.Business.DTos.EmployeesDTOS;
using Hr.Business.Exceptions;
using Hr.Business.Services.Abstracts;
using Hr.DataAccess.Context;
using HrProject.Entities;

namespace Hr.Business.Services.Impelementation;

public class EmployeeService : IEmployees
{
    private DbContext _context;
    public EmployeeService(DbContext context)
    {
        _context = context;
    }
    public void Create( EmployeesCreateDTO dto)
    {
        if(string.IsNullOrEmpty(dto.Name))
        {
            throw new ArgumentNullException("Name not be null");
        }
        int age = DateTime.Now.Year - dto.BirthDate.Year;

        if (dto.BirthDate.Date > DateTime.Now.AddYears(-age))
        {
            age--;
        }
        if (age < 18)
        {
            throw new ArgumentException("Yaş 18-dən kiçik ola bilməz!");
        }
        Empoyees empoyees1=_context.Empoyees.Find(c=>c.FinCode.Trim().ToLower()==dto.FinCode.ToLower().Trim());
        if(empoyees1 is not null)
        {
            throw new DublicateException($"The Fincod {dto.FinCode} already exists");
        }
        Empoyees empoyees = new Empoyees()
        {
            Name = dto.Name,
            BirthDate = dto.BirthDate,
            SurName = dto.SurName,
            LastName = dto.LastName,
            FinCode = dto.FinCode
        };
        _context.Empoyees.Add(empoyees);
    }

    public void Delete(int id)
    {
        Empoyees empoyees = _context.Empoyees.Find(c => c.Id == id);
        if (empoyees is null)
        {
            throw new NotFoundException($"Not found {id}");
        }
        _context.Empoyees.Remove(empoyees);
    }

    public List<Empoyees> GetAll()
    {
        List<Empoyees> empoyees=new List<Empoyees>();
        empoyees=_context.Empoyees;
        if(empoyees is null)
        {
            throw new NotFoundException("Not Found");      
        }
        return empoyees;
    }

    public Empoyees GetById(int id)
    {
        Empoyees empoyees=_context.Empoyees.Find(c=>c.Id==id);
        if(empoyees is null)
        {
            throw new NotFoundException($"Not found this {id}");
        }
        return empoyees;
    }

    public Empoyees GetByName(string name)
    {
        Empoyees empoyees = _context.Empoyees.Find(c => c.Name.Trim().ToLower().Equals(name.ToLower().Trim()));
        if(empoyees is null)
        {
            throw new NotFoundException($"Not found this name {name}");
        }
        return empoyees;
    }

    public void Update(int id,EmployeesCreateDTO dto)
    {
        Empoyees empoyees = _context.Empoyees.Find(c => c.Id == id);
        if(empoyees is null)
        {
            throw new NotFoundException($"Not found {id}");
        }
        if(dto.Name is null)
        {
            throw new ArgumentNullException("Not null");
        }
        empoyees.Name = dto.Name;
        empoyees.SurName = dto.SurName ??   empoyees.SurName;
        empoyees.LastName = dto.LastName ?? empoyees.LastName;

        if (!string.IsNullOrWhiteSpace(dto.FinCode))
        {
            empoyees.FinCode = dto.FinCode;
        }
        if (dto.BirthDate != default(DateTime))
        {
            int age = DateTime.Now.Year - dto.BirthDate.Year;
            if (dto.BirthDate > DateTime.Now.AddYears(-age)) age--;

            if (age < 18)
            {
                throw new ArgumentException("Employee must be at least 18 years old");
            }

            empoyees.BirthDate = dto.BirthDate;
        }
    }
}
