using TaskFlowApi.Dtos;
using TaskFlowApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("projetos")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly IProjetoService _projetoService;

        public ProjetosController(IProjetoService projetoService)
        {
            _projetoService = projetoService;
        }

        // GET: /projetos
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var projetos = await _projetoService.GetAllAsync();
            return Ok(projetos);
        }

        // GET: /projetos/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var projeto = await _projetoService.GetByIdAsync(id);

            if (projeto is null)
            {
                return NotFound(new { Mensagem = $"Projeto {id} não encontrado" });
            }

            return Ok(projeto);
        }

        // POST: /projetos
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProjetoDto dto)
        {
            var projeto = await _projetoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = projeto.Id }, projeto);
        }

        // PUT: /projetos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ProjetoUpdateDto dto)
        {
            var atualizado = await _projetoService.UpdateAsync(id, dto);

            if (!atualizado)
            {
                return NotFound(new { Mensagem = $"Projeto {id} não encontrado" });
            }

            return NoContent();
        }

        // DELETE: /projetos/{id}?confirmar=true
        // Exige confirmação explícita para evitar exclusão acidental (RNF4 do Requisito 03).
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromQuery] bool confirmar = false)
        {
            if (!confirmar)
            {
                return BadRequest(new
                {
                    Mensagem = "Exclusão não confirmada. Reenvie a requisição com ?confirmar=true para excluir o projeto."
                });
            }

            var removido = await _projetoService.DeleteAsync(id);

            if (!removido)
            {
                return NotFound(new { Mensagem = $"Projeto {id} não encontrado" });
            }

            return NoContent();
        }
    }
}
