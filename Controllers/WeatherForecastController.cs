using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpGet("hello")]
        public IActionResult Hello() => Ok(new { value = "hello" });

        [HttpGet("student")]
        public IActionResult Student() => Ok(new { lastname = "Tañega Jr.", firstname = "Christopher", middlename = "Mendieta", course = "BSIT" });

        [HttpPost("hello")]
        public IActionResult HelloPost([FromBody] HelloPostRequest greeting) => Ok(new {value = greeting});

        [HttpPut("hello")]
        public IActionResult HelloPut([FromBody] HelloPutRequest greeting)  => Ok(new { updated =greeting });

        [HttpDelete("hello")]
        public IActionResult Hello(int id) => BadRequest(new { id = id, message = "Id not Found." });

        [HttpGet("hello/{name}")]
        public IActionResult HelloAgain([string name]) => Ok(new { value "hello " + name });


        

    
    public class HelloPostRequest
        {
        public required string Greetings { get; set; }
        public required string lastname { get; set; }
        }

    public class HelloPutRequest
        {
            public required string Greetings { get; set; }
            public required string lastname { get; set; }
        }
    }   
}
