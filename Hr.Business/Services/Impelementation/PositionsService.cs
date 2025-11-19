using Hr.Business.DTos.PositionDTO;
using Hr.Business.Exceptions;
using Hr.Business.Services.Abstracts;
using Hr.DataAccess.Context;
using HrProject.Entities;
using System.Security.Cryptography.X509Certificates;

namespace Hr.Business.Services.Impelementation;

public class PositionsService : IPositions
{
    private DbContext _dbContext;

    public PositionsService(DbContext context)
    {
        _dbContext = context;
    }

    public void Create(string name, string depname, string divname)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Position name not be null");
        }
        Departments departmentExists = _dbContext.Departments.Find(d=>d.Name.ToLower().Trim()==depname.Trim().ToLower());
        
        if (departmentExists is null)
            throw new NotFoundException($"Department '{depname}' not found in the Departments");

        Divisions divisionsExists=_dbContext.Divisions.Find(d=>d.Name.ToLower().Trim()==divname.Trim().ToLower());
        if (divisionsExists is null)
        {
            throw new NotFoundException($"Division '{divname}' not found in the Divisions");
        }

        bool exists = _dbContext.Positions.Any(c => c.Name.Trim().ToLower().Equals(name.Trim().ToLower()));

        if (exists)
        {
            throw new DublicateException("Have Dublicate");
        }
        Positions positions = new Positions()
        {
            Name = name,
            DepartmentName = depname, // birbaşa set et
            DivisionName = divname
        };

        _dbContext.Positions.Add(positions);
    }

    public void Delete(int id)
    {
        Positions? positions = _dbContext.Positions.Find(c=>c.Id==id);
        if (positions == null)
        {
            throw new NotFoundException("Not found position");
        }
        _dbContext.Positions.Remove(positions);
    }

    public List<Positions> GetAll()
    {
        List<Positions> list = new List<Positions>();
        list= _dbContext.Positions;
        if(list is null)
        {
            throw new NotFoundException("Not found");
        }
        return list;
    }

    public void Update(int id,PositionUpdateDTO dto)
    {
        Positions positions=_dbContext.Positions.Find(c=>c.Id== id);
        if (positions is null) 
        {
            throw new NotFoundException($"Not found this {id} in the positions ");
        }
        if (dto.Name is null)
        {
            throw new ArgumentNullException("Position Name not be Null");
        }
        if (!string.IsNullOrWhiteSpace(dto.Name))
        {
            positions.Name = dto.Name;
        }

        if (!string.IsNullOrWhiteSpace(dto.DepartmentName))
        {
            Departments? department = _dbContext.Departments
                .FirstOrDefault(d => d.Name.Trim().ToLower() == dto.DepartmentName.Trim().ToLower());

            if (department is null)
                throw new NotFoundException($"Department '{dto.DepartmentName}' not found");

            positions.DepartmentName = department.Name;
        }

        if (!string.IsNullOrWhiteSpace(dto.DivisionName))
        {
            Divisions? division = _dbContext.Divisions
                .FirstOrDefault(d => d.Name.Trim().ToLower() == dto.DivisionName.Trim().ToLower());

            if (division is null)
                throw new NotFoundException($"Division '{dto.DivisionName}' not found");

            positions.DivisionName = division.Name;
        }
    }

}
