using Hr.Business.DTos.PositionDTO;
using Hr.Business.Services.Impelementation;
using HrProject.Entities;

namespace Hr.Business.Services.Abstracts;

public interface IPositions
{
    void Create(string name, string depname, string divname);
    void Update(int id,PositionUpdateDTO dto);
    void Delete(int id);
    
    List<Positions> GetAll();


}
