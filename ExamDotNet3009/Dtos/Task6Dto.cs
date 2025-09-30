namespace ExamDotNet3009.Dtos;

public class Task6Dto
{
    public string CountryName { get; set; }
    public string CityName { get; set; }
    
    public ICollection<Person> People { get; set; } = new List<Person>();
}