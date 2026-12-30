using JsonArchitectureGroupTask.Model;

namespace JsonArchitectureGroupTask.Services.Abstract;

public interface IGroupService : IBaseService<Group>
{
    int GetGroupStudentCount(int groupId);
    double GetMaxScoreStudentByGroupId(int groupId);
}
