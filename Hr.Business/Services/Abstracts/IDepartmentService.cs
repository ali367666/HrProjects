using HrProject.Entities;
using System.Runtime.InteropServices;

namespace Hr.Business.Services.Abstracts;

public interface IDepartmentService
{
    void Create(string name);
    void Delete(int id,string name);
    void Update(int id,string newName,bool?isactive);

    List<Departments> GetAll();
    Departments GetById(int id);
    Departments GetByName(string name); 
}
