using Microsoft.AspNetCore.Mvc;

namespace ExamDotNet3009.Controllers;

[ApiController]
[Route("[controller]")]
public class LinqController(ILinqService service):Controller
{
    [HttpGet("Task10")]
    public IActionResult Task10(int minAge, int maxAge)
    {
        return Ok(service.Task10(minAge, maxAge));
    }
    [HttpGet("Task9")]
    public IActionResult Task9()
    {
        return Ok(service.Task9());
    }
    [HttpGet("Task8")]
    public IActionResult Task8()
    {
        return Ok(service.Task8());
    }
    [HttpGet("Task7")]
    public IActionResult Task7()
    {
        return Ok(service.Task7());
    }
    [HttpGet("Task6")]
    public IActionResult Task6()
    {
        return Ok(service.Task6());
    }
    [HttpGet("Task5")]
    public IActionResult Task5()
    {
        return Ok(service.Task5());
    }

    [HttpGet("Task4")]
    public IActionResult Task4()
    {
        return Ok(service.Task4());
    }
    
    [HttpGet("Task2")]
    public IActionResult Task2()
    {
        return Ok(service.Task2());
    }
    [HttpGet("Task1")]
    public IActionResult Task1()
    {
        return Ok(service.Task1());
    }
}