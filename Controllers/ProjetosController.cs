using ExoApi.DTOs;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/projetos")]
[Produces("application/json")]
public class ProjetosController(IProjetoService service) : ControllerBase
{
    /// <summary>Lista todos os projetos.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar() => Ok(await service.ListarAsync());

    /// <summary>Consulta um projeto pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(int id)
    {
        var projeto = await service.ObterPorIdAsync(id);
        return projeto is null ? NotFound(new { mensagem = "Projeto não encontrado." }) : Ok(projeto);
    }

    /// <summary>Cadastra um projeto. Requer autenticação.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar(CriarProjetoDto dto)
    {
        try
        {
            var projeto = await service.CriarAsync(dto);
            return CreatedAtAction(nameof(Obter), new { id = projeto.Id }, projeto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Atualiza todos os dados de um projeto. Requer autenticação.</summary>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Atualizar(int id, AtualizarProjetoDto dto)
    {
        try
        {
            var projeto = await service.AtualizarAsync(id, dto);
            return projeto is null
                ? NotFound(new { mensagem = "Projeto não encontrado." })
                : Ok(projeto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Exclui um projeto. Somente usuários Admin podem executar.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluido = await service.ExcluirAsync(id);
        return excluido ? NoContent() : NotFound(new { mensagem = "Projeto não encontrado." });
    }
}
