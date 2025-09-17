using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
        => Ok(new { message = "API funcionando!" });

    [HttpPost]
    public IActionResult Post([FromBody] dynamic body)
        => Ok(new { message = $"Olá, {body?.name ?? "desconhecido"}!" });
}
