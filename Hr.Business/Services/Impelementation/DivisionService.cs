using Hr.Business.Exceptions;
using Hr.Business.Services.Abstracts;
using Hr.DataAccess.Context;
using HrProject.Entities;

namespace Hr.Business.Services.Impelementation;

public class DivisionService:IDivisionService
{
    private DbContext _context { get; }

    public DivisionService(DbContext dbContext)
    {
        _context = dbContext;
    }

    public void Create(string name, string depname)
    {
        if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(depname))
        {
            throw new ArgumentNullException("Division name or Department Name not be null or empty");
        }
        bool exists=_context.Divisions.Any(d=>d.Name.Trim().ToLower().Equals(name.Trim().ToLower()));
        if(exists)
        {
            throw new DublicateException("Division not be dublicate");
        }
        Divisions divisions = new Divisions
        {
            Name = name,
            DepartmentName = depname,
        };
        _context.Divisions.Add(divisions);

        

    }

    public void Delete(int id, string name)
    {
        Divisions? divisions=_context.Divisions.Find(c=>c.Id==id);
        if(divisions==null)
        {
            throw new NotFoundException("Not Found Division");
        }
        _context.Divisions.Remove(divisions);
    }

    public void Update(int id, string newname, string? newdepname)
    {
        Divisions divisions = _context.Divisions.Find(c => c.Id == id);
        if(divisions is null)
        {
            throw new NotFoundException($"Not found {id}");
        }
        bool exsname = _context.Divisions.Any(c => c.Name.ToLower().Trim().Equals(newname.Trim().ToLower()));
        if (exsname)
        {
            throw new DublicateException($"Division name '{newname}' already exists.");
        }
        divisions.Name = newname;
        Departments departments = new();
        if (newdepname!=departments.Name)
        {
            throw new NotFoundException($"This department name {newdepname} is not exist");
        }
        divisions.DepartmentName = newdepname;
    }

    public List<Divisions> GetAll()
    {
        List<Divisions> divisions= new List<Divisions>();
        divisions=_context.Divisions;
        if(divisions is null)
        {
            throw new NotFoundException("Not found division");
        }
        return divisions;
    }

    public Divisions GetById(int id)
    {
        Divisions divisions = _context.Divisions.Find(c=>c.Id==id);
        if( divisions is null)
        {
            throw new NotFoundException($"This {id} id not found");
        }
        return divisions;
    }

    public Divisions GetByName(string name)
    {
        Divisions divisions = _context.Divisions.Find(c => c.Name.Trim().ToLower().Equals(name.Trim().ToLower()));
        if(divisions is null)
        {
            throw new NotFoundException($"Not found division {name}");
        }
        return divisions;
    }
}
