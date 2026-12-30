namespace JsonArchitectureGroupTask.Repository.Abstract;

public interface IJsonRepository<T>
{
    List<T> LoadData();
    void SaveData(List<T> data);
}
