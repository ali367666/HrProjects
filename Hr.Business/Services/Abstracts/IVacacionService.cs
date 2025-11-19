using Hr.Business.DTos.VacacionDTOs;
using Hr.Core.Entities;

namespace Hr.Business.Services.Abstracts;

public interface IVacacionService
{
    void Create(string name);
    void Update(int id,UpdateVacasionDTO dto);
    void Delete(int id);
    List<Vacacion> GetAll();
    Vacacion GetById(int id);
    Vacacion GetByName(string name);
}
