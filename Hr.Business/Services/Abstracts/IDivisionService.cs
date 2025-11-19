using HrProject.Entities;

namespace Hr.Business.Services.Abstracts;

public interface IDivisionService
{
    void Create(string name,string depname);
    void Delete(int id,string name);
    void Update(int id, string newname,string newdepname);

    List<Divisions> GetAll();
    Divisions GetById(int id);
    Divisions GetByName(string name);
}
