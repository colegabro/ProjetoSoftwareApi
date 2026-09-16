using TaskFlowApi.Dtos;
using TaskFlowApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("comentarios")]
    [ApiController]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioService _comentarioService;

        public ComentariosController(IComentarioService comentarioService)
        {
            _comentarioService = comentarioService;
        }

        // GET: /comentarios?idTarefa={idTarefa}
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int idTarefa)
        {
            var comentarios = await _comentarioService.GetAllByTarefaAsync(idTarefa);
            return Ok(comentarios);
        }

        // POST: /comentarios
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ComentarioDto dto)
        {
            var comentario = await _comentarioService.CreateAsync(dto);
            return Ok(comentario);
        }
    }
}
