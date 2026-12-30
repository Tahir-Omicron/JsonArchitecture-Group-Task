using JsonArchitectureGroupTask.Database;
using JsonArchitectureGroupTask.Model;
using JsonArchitectureGroupTask.Services.Concrete;

namespace JsonArchitectureGroupTask;

class Program
{
    static void Main(string[] args)
    {
        AcademyDb academyDb = new AcademyDb();
        GroupService groupService = new GroupService(academyDb);

        if (groupService.GetAll().Count == 0)
        {
            Group group1 = new Group
            {
                Id = 1,
                GroupName = "FSDE_1_26_8_az",
                Students = new List<Student>
                {
                    new Student { Id = 1, Name = "Tahir", Surname = "Quliyev", Score = 11.5 },
                    new Student { Id = 2, Name = "Aysel", Surname = "Mammadova", Score = 10.0 }
                }
            };

            Group group2 = new Group
            {
                Id = 2,
                GroupName = "FSDE_2_26_4_az",
                Students = new List<Student>
                {
                    new Student { Id = 3, Name = "Murad", Surname = "Aliyev", Score = 9.0 },
                    new Student { Id = 4, Name = "Nigar", Surname = "Hasanova", Score = 12.0 }
                }
            };

            groupService.Add(group1);
            groupService.Add(group2);
            academyDb.SaveChange();
            Console.WriteLine("Qruplar groups.json faylina yazildi.");
        }
        else
        {
            Console.WriteLine("Qruplar groups.json faylindan oxundu.");
        }

        Console.WriteLine("\nButun qruplar:");
        foreach (Group group in groupService.GetAll())
        {
            Console.WriteLine($"Id: {group.Id}, Ad: {group.GroupName}");
            Console.WriteLine($"Telebe sayi: {groupService.GetGroupStudentCount(group.Id)}");
            Console.WriteLine($"En yuksek bal: {groupService.GetMaxScoreStudentByGroupId(group.Id)}");

            foreach (Student student in group.Students)
            {
                Console.WriteLine($"  - {student.Name} {student.Surname} ({student.Score})");
            }
        }
    }
}
