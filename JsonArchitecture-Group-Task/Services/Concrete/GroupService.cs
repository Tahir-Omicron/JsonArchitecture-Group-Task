using JsonArchitectureGroupTask.Database;
using JsonArchitectureGroupTask.Model;
using JsonArchitectureGroupTask.Services.Abstract;

namespace JsonArchitectureGroupTask.Services.Concrete;

public class GroupService : BaseService, IGroupService
{
    public GroupService(AcademyDb database) : base(database)
    {
    }

    public void Add(Group entity)
    {
        database.Groups.Add(entity);
    }

    public List<Group> GetAll()
    {
        return database.Groups.ToList();
    }

    public Group? GetById(int id)
    {
        return database.Groups.FirstOrDefault(g => g.Id == id);
    }

    public int GetGroupStudentCount(int groupId)
    {
        Group? group = GetById(groupId);
        if (group == null)
            return 0;

        return group.Students.Count;
    }

    public double GetMaxScoreStudentByGroupId(int groupId)
    {
        Group? group = GetById(groupId);
        if (group == null || group.Students.Count == 0)
            return 0;

        return group.Students.Max(s => s.Score);
    }

    public void Remove(int id)
    {
        Group? group = GetById(id);
        if (group != null)
        {
            database.Groups.Remove(group);
        }
    }

    public void Update(int id, Group entity)
    {
        Group? group = GetById(id);
        if (group != null)
        {
            group.GroupName = entity.GroupName;
            group.Students = entity.Students;
        }
    }
}
