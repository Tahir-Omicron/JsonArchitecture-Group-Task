using JsonArchitectureGroupTask.Model;
using JsonArchitectureGroupTask.Repository.Concrete;

namespace JsonArchitectureGroupTask.Database;

public class AcademyDb
{
    public List<Group> Groups { get; set; }
    private readonly JsonRepository<Group> _groupRepository;

    public AcademyDb()
    {
        _groupRepository = new JsonRepository<Group>("groups.json");
        Groups = _groupRepository.LoadData();
    }

    public void SaveChange()
    {
        _groupRepository.SaveData(Groups);
    }
}
