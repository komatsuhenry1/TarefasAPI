using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TarefasAPI.Application.DTOs;
using TarefasAPI.Application.Services;
using TarefasAPI.Application.Services.Interfaces;

namespace TarefasAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _tarefaService;

    public TarefasController(ITarefaService tarefaService)
    {
        _tarefaService = tarefaService;
    }

    [HttpPost]
    public async Task<IActionResult> CriarTarefa([FromBody] CriarTarefaRequestDTO criarTarefaRequestDTO)
    {
        var tarefa = await _tarefaService.Create(criarTarefaRequestDTO);
        return CreatedAtAction(nameof(CriarTarefa), new { id = tarefa.Id }, tarefa);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetTarefaById(Guid id)
    {
        try
        {
            var tarefa = await _tarefaService.GetById(id);
            return Ok(tarefa);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllTarefas()
    {
        var tarefas = await _tarefaService.GetAll();
        return Ok(tarefas);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTarefa(Guid id, [FromBody] AtualizarTarefaRequestDTO atualizarTarefaRequestDTO)
    {
        var updatedTarefa = await _tarefaService.Update(id, atualizarTarefaRequestDTO);
        return Ok(updatedTarefa);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTarefa(Guid id)
    {
        try
        {
            await _tarefaService.DeleteTarefa(id);
            return Ok(new { id = id, mensagem = "Tarefa deletada com sucesso" });
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}