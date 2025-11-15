namespace WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class Test
{
    [HttpGet]
    public string Get()
    {
        return "Hello from Test controller!";
    }
}