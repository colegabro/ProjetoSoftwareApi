using TaskFlowApi.Dtos;
using TaskFlowApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("projetos/{idProjeto}/membros")]
    [ApiController]
    public class ProjetoMembrosController : ControllerBase
    {
        private readonly IProjetoUsuarioService _projetoUsuarioService;

        public ProjetoMembrosController(IProjetoUsuarioService projetoUsuarioService)
        {
            _projetoUsuarioService = projetoUsuarioService;
        }

        // GET: /projetos/{idProjeto}/membros
        [HttpGet]
        public async Task<IActionResult> Get(int idProjeto)
        {
            var membros = await _projetoUsuarioService.GetMembrosAsync(idProjeto);
            return Ok(membros);
        }

        // POST: /projetos/{idProjeto}/membros
        [HttpPost]
        public async Task<IActionResult> Post(int idProjeto, [FromBody] ProjetoUsuarioDto dto)
        {
            var membro = await _projetoUsuarioService.AddMembroAsync(idProjeto, dto);

            if (membro is null)
            {
                return NotFound(new { Mensagem = $"Projeto {idProjeto} não encontrado" });
            }

            return Ok(membro);
        }

        // DELETE: /projetos/{idProjeto}/membros/{idUsuario}
        [HttpDelete("{idUsuario}")]
        public async Task<IActionResult> Delete(int idProjeto, int idUsuario)
        {
            var removido = await _projetoUsuarioService.RemoveMembroAsync(idProjeto, idUsuario);

            if (!removido)
            {
                return BadRequest(new { Mensagem = "Não foi possível remover o membro (não encontrado ou é o criador do projeto)" });
            }

            return NoContent();
        }
    }
}
