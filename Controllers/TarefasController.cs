using TaskFlowApi.Dtos;
using TaskFlowApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("tarefas")]
    [ApiController]
    public class TarefasController : ControllerBase
    {
        private readonly ITarefaService _tarefaService;

        public TarefasController(ITarefaService tarefaService)
        {
            _tarefaService = tarefaService;
        }

        // GET: /tarefas?idProjeto={idProjeto}
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int idProjeto)
        {
            var tarefas = await _tarefaService.GetAllByProjetoAsync(idProjeto);
            return Ok(tarefas);
        }

        // GET: /tarefas/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tarefa = await _tarefaService.GetByIdAsync(id);

            if (tarefa is null)
            {
                return NotFound(new { Mensagem = $"Tarefa {id} não encontrada" });
            }

            return Ok(tarefa);
        }

        // POST: /tarefas
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TarefaDto dto)
        {
            var tarefa = await _tarefaService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = tarefa.Id }, tarefa);
        }

        // PUT: /tarefas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] TarefaUpdateDto dto)
        {
            var atualizada = await _tarefaService.UpdateAsync(id, dto);

            if (!atualizada)
            {
                return NotFound(new { Mensagem = $"Tarefa {id} não encontrada" });
            }

            return NoContent();
        }

        // DELETE: /tarefas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var removida = await _tarefaService.DeleteAsync(id);

            if (!removida)
            {
                return NotFound(new { Mensagem = $"Tarefa {id} não encontrada" });
            }

            return NoContent();
        }
    }
}
