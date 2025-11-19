using Hr.Business.DTos.VacacionDTOs;
using Hr.Business.Exceptions;
using Hr.Business.Services.Abstracts;
using Hr.Core.Entities;
using Hr.DataAccess.Context;

namespace Hr.Business.Services.Impelementation;

public class VacacionService : IVacacionService
{
    private DbContext _dbContext;
    public VacacionService(DbContext context)
    {
        _dbContext = context;
    }
    public void Create(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Vacacion not be null");
        }
        bool dblct = _dbContext.Vacacions.Any(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
        if (dblct)
        {
            throw new DublicateException("This Vacanci already exists");
        }
        Vacacion vacacion = new Vacacion
        {
            Name = name,
        };
        _dbContext.Vacacions.Add(vacacion);      
    }
    public void Delete(int id)
    {
        Vacacion vacacion=_dbContext.Vacacions.Find(s=>s.Id == id);
        if (vacacion is null)
        {
            throw new NotFoundException($"This Vacanci {id} dont exists");
        }
        _dbContext.Vacacions.Remove(vacacion);
    }

    public List<Vacacion> GetAll()
    {
        var vacacions = _dbContext.Vacacions.Where(c => c.IsActive == true).ToList();

        if (!vacacions.Any())
        {
            throw new NotFoundException("No active vacations found");
        }

        return vacacions;

    }

    public Vacacion GetById(int id)
    {
        Vacacion vacacion=_dbContext.Vacacions.Find(c=>c.Id== id);
        if(vacacion is null)
        {
            throw new NotFoundException($"Not found Vacancy {id} not found");
        }
        return vacacion;      
    }
    public Vacacion GetByName(string name)
    {
        Vacacion vacacion = _dbContext.Vacacions.Find(c=>c.Name.ToLower().Trim()==name.Trim().ToLower());
        if(vacacion is null)
        {
            throw new NotFoundException($"Not Found Vacancy {name} not found");
        }
        return vacacion;
    }
    public void Update(int id,UpdateVacasionDTO dto)
    {
        Vacacion vacacion=_dbContext.Vacacions.Find(c=>c.Id==id);
        if( vacacion is null)
        {
            throw new NotFoundException("Not found this vacacition");
        }
        bool exists = _dbContext.Vacacions.Any(c => c.Name == dto.Name);
        if (exists)
        {
            throw new DublicateException("Already exists this vacation");
        }
        vacacion.Name= dto.Name??vacacion.Name;
        vacacion.CreateDate= dto.CreateDate??vacacion.CreateDate;
        vacacion.IsActive = dto.IsActive ?? vacacion.IsActive;
    }
}
