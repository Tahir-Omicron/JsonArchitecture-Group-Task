using JsonArchitectureGroupTask.Model;

namespace JsonArchitectureGroupTask.Services.Abstract;

public interface IBaseService<T> where T : BaseModel
{
    void Add(T entity);
    void Remove(int id);
    void Update(int id, T entity);
    List<T> GetAll();
    T? GetById(int id);
}
