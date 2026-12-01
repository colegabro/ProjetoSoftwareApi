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

        // POST: /projetos/{idProjeto}/membros?idUsuarioSolicitante={id}
        // Apenas Admin do projeto pode adicionar membros (RNF3 do Requisito 04).
        [HttpPost]
        public async Task<IActionResult> Post(int idProjeto, [FromQuery] int idUsuarioSolicitante, [FromBody] ProjetoUsuarioDto dto)
        {
            if (!await _projetoUsuarioService.EhAdminAsync(idProjeto, idUsuarioSolicitante))
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { Mensagem = "Apenas usuários com papel de Admin no projeto podem adicionar membros" });
            }

            var membro = await _projetoUsuarioService.AddMembroAsync(idProjeto, dto);

            if (membro is null)
            {
                return NotFound(new { Mensagem = $"Projeto {idProjeto} não encontrado" });
            }

            return Ok(membro);
        }

        // DELETE: /projetos/{idProjeto}/membros/{idUsuario}?idUsuarioSolicitante={id}
        // Apenas Admin do projeto pode remover membros (RNF3 do Requisito 04).
        [HttpDelete("{idUsuario}")]
        public async Task<IActionResult> Delete(int idProjeto, int idUsuario, [FromQuery] int idUsuarioSolicitante)
        {
            if (!await _projetoUsuarioService.EhAdminAsync(idProjeto, idUsuarioSolicitante))
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { Mensagem = "Apenas usuários com papel de Admin no projeto podem remover membros" });
            }

            var removido = await _projetoUsuarioService.RemoveMembroAsync(idProjeto, idUsuario);

            if (!removido)
            {
                return BadRequest(new { Mensagem = "Não foi possível remover o membro (não encontrado ou é o criador do projeto)" });
            }

            return NoContent();
        }
    }
}
