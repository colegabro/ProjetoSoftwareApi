using TaskFlowApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("notificacoes")]
    [ApiController]
    public class NotificacoesController : ControllerBase
    {
        private readonly INotificacaoService _notificacaoService;

        public NotificacoesController(INotificacaoService notificacaoService)
        {
            _notificacaoService = notificacaoService;
        }

        // GET: /notificacoes?idUsuario={id}
        // GET: /notificacoes?idUsuario={id}&apenasNaoLidas=true
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int idUsuario, [FromQuery] bool apenasNaoLidas = false)
        {
            var notificacoes = await _notificacaoService.GetByUsuarioAsync(idUsuario, apenasNaoLidas);
            return Ok(notificacoes);
        }
    }
}
