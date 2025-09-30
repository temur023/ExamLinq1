public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<City> Cities { get; set; } = new List<City>();
}

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Population { get; set; }

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public ICollection<Person> People { get; set; } = new List<Person>();
}

public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }

    public int CityId { get; set; }
    public City City { get; set; } = null!;
}