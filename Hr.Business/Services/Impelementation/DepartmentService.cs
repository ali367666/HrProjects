using Hr.Business.Exceptions;
using Hr.Business.Services.Abstracts;
using Hr.DataAccess.Context;
using HrProject.Entities;

namespace Hr.Business.Services.Impelementation;

public class DepartmentService : IDepartmentService
{
    private DbContext _context { get; }
    public DepartmentService(DbContext dbContext)
    {
        _context = dbContext;
    }
    public void Create(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Name cannot be null or empty");
        }
        bool result=_context.Departments.Any(x => x.Name.Trim().ToLower().Equals(name.Trim().ToLower()));
        if (result)
        {
            throw new DublicateException($"Department name {name} already exists. ");
        }
        Departments department = new Departments
        {
            Name = name
        };
        _context.Departments.Add(department);
        
    }

    public void Delete(int id, string name)
    {
        Departments? departments = _context.Departments.Find(c=>c.Id==id);
        if (departments==null)
        {
            throw new NotFoundException($"Department {id} not found");

        }
        _context.Departments.Remove(departments);       
    }
    public List<Departments> GetAll()
    {
        List<Departments> result=new List<Departments>();
        result = _context.Departments;
        if(result is null)
        {
            throw new NotFoundException("Not found");
        }
        return result;
    }
    public void Update(int id, string newName,bool?isactive)
    {
        Departments departments = _context.Departments.Find(c => c.Id == id);
        if(departments is null)
        {
            throw new NotFoundException($"Not found this {id}");
        }
        departments.Name = newName;
        if(isactive.HasValue)
        {
            departments.IsActive = isactive;
        }

    }

    public Departments GetById(int id)
    {
        Departments departments = _context.Departments.Find(c=>c.Id==id);
        if(departments is null)
        {
            throw new NotFoundException($"Not found this {id}" );
        }
        return departments;
        
    }

    public Departments GetByName(string name)
    {
        Departments departments = _context.Departments.Find(x => x.Name.ToLower().Trim().Equals(name.ToLower().Trim()));
        if(departments is null)
        {
            throw new NotFoundException($"Not Found {name}");
        }
        return departments;
    }
}
