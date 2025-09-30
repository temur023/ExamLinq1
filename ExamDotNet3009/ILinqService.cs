using ExamDotNet3009.Dtos;

namespace ExamDotNet3009;

public interface ILinqService
{
    List<Task10Dto> Task10(int minAge, int maxAge); 
    List<Task9Dto> Task9();
    List<Task8Dto> Task8();
    List<City> Task7(); 
    List<Task6Dto> Task6();
    List<Task5Dto> Task5();
    List<City> Task4();
    List<City> Task2();
    List<Task1Dto> Task1();

}