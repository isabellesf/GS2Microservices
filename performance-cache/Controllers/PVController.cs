using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Service;
using System.Net;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class PromptsController : ControllerBase
{
    private readonly IVService _vService;


    public PromptsController(IVService vService)
    {
        _vService = vService;
        
    }

    [HttpPost]
    public IActionResult Cadastrar([FromBody] PromptDTO prompt)
    {
        try
        {
            _vService.CriandoPrompt(prompt);
            return Ok("");
        }
        catch (Exception ex)
        {
            
            return StatusCode(500, "");
        }
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {

            var lista = _vService.ListarTodosPromptsDisponiveis();

            if (lista == null || !lista.Any())
            {
             
                return Ok(new List<PromptVersaoDTO>());
            }

            
            return Ok(lista);
        }
        catch (Exception ex)
        {
            return StatusCode((int)HttpStatusCode.InternalServerError,
                new { message = "", timestamp = DateTime.UtcNow });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] PromptDTO prompt)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "", timestamp = DateTime.UtcNow });
            }

            if (prompt == null)
            {
                return BadRequest(new { message = "", timestamp = DateTime.UtcNow });
            }

            
            if (string.IsNullOrWhiteSpace(prompt.texto))
            {
                return BadRequest(new
                {
                    message = "",
                    timestamp = DateTime.UtcNow
                });
            }

 

            _versionamentoPromptsService.AtualizarPrompt(id, prompt);
          
            return NoContent();
        }
        catch (Exception ex)
        {
           
            return StatusCode((int)HttpStatusCode.InternalServerError,
                new { message = "Erro", timestamp = DateTime.UtcNow });
        }
    }
}