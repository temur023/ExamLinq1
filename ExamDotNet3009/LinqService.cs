using ExamDotNet3009.Dtos;

namespace ExamDotNet3009;

//
// ### Task 4
//
// Метод LINQ: найти все города, в которых нет людей (пустой список жителей).

public class LinqService(AppDbContext context):ILinqService
{
    public List<Task1Dto> Task1()
    {
        var query = (from p in context.People
            join c in context.Cities on p.CityId equals c.Id
            where c.Population > 3_000_000
            select new Task1Dto()
            {
                CityId = p.CityId,
                CityName = c.Name,
                PersonName = p.Name
            }).ToList();
        return query;
    }
    //
    public List<City> Task2()
    {
        var query = (from c in context.Cities
            select new City()
            {
                Name = c.Name,
                Population = c.Population
            }).ToList();
        return query;
    }
    // public List<City> Task3()
    // {
    //     var query = (from c in context.Cities
    //         join c2 in context.Countries on c.CountryId equals c2.Id
    //         select new City()
    //         {
    //             Name = c.Name,
    //             Population = c.Population
    //         })
    // }

    public List<City> Task4()
    {
        var query = (from c in context.Cities
            join p in context.People on c.Id equals p.CityId
            where c.Id != p.CityId
            select new City()
            {
                Id = c.Id
            }).ToList();
        return query;
    }

    public List<Task5Dto> Task5()
    {
        var query = (from c in context.Cities
            join c2 in context.Countries on c.CountryId equals c2.Id
            group c by c.Name
            into g
            select new Task5Dto()
            {
                Country = g.Key,
                City = g.Max(p=>p.Population)
            }).ToList();
        return query;
    }
    
    public List<Task6Dto> Task6()
    {
        var query = (from p in context.People
            join c in context.Cities on p.CityId equals c.Id
            join c2 in context.Countries on c.CountryId equals c2.Id
            select new Task6Dto()
            {
                CountryName = c2.Name,
                CityName = c.Name,
                People = c.People
            }).ToList();
        return query;
    }
    
    public List<City> Task7()
    {
        var query = (from c in context.Cities
            join p in context.People on c.Id equals p.CityId
            where p.Name == "Dilnoza"
            select new City()
            {
                Name = c.Name
            }).ToList();
        return query;
    }
    public List<Task8Dto> Task8()
    {
        var query = (from c in context.Cities
            join p in context.People on c.Id equals p.CityId
            group p by c.Id
            into g
            select new Task8Dto()
            {
                CityId = g.Key,
                EldestPerson = g.Max(p => p.Age)
            }).ToList();
        return query;
    }
    
    public List<Task9Dto> Task9()
    {
        var query = (from c in context.Countries
            join c2 in context.Cities on c.Id equals c2.CountryId
            join p in context.People on c2.Id equals p.CityId
            group p by c.Id
            into g
            select new Task9Dto()
            {
                CountryId = g.Key,
                YoungestPerson = g.Min(p => p.Age)
            }).ToList();
        return query;
    }

    public List<Task10Dto> Task10(int minAge, int maxAge)
    {
        var query = (from c in context.Cities
            join p in context.People on c.Id equals p.CityId
            where p.Age > minAge && p.Age < maxAge
            group p by c.Id
            into g
            select new Task10Dto()
            {
                CityId = g.Key,
                NumberOfPeople = g.Count()
            }).OrderByDescending(g => g.NumberOfPeople).Take(1).ToList();
        return query;
    }
}
    