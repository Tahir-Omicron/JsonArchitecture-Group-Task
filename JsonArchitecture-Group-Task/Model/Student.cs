namespace JsonArchitectureGroupTask.Model;

public class Student : BaseModel
{
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public double Score { get; set; }
}
