using JsonArchitectureGroupTask.Database;

namespace JsonArchitectureGroupTask.Services.Abstract;

public abstract class BaseService
{
    protected AcademyDb database { get; }

    protected BaseService(AcademyDb database)
    {
        this.database = database;
    }
}
