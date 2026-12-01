using TaskFlowApi.Dtos;
using TaskFlowApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Controllers
{
    [Route("usuarios")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // GET: /usuarios
        // GET: /usuarios?email=maria@email.com  (busca por email, usada para adicionar membros - RNF2 do Requisito 04)
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? email = null)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                var encontrado = await _usuarioService.GetByEmailAsync(email.Trim());

                if (encontrado is null)
                {
                    return NotFound(new { Mensagem = $"Nenhum usuário encontrado com o email {email.Trim()}" });
                }

                return Ok(UsuarioResponseDto.De(encontrado));
            }

            var usuarios = await _usuarioService.GetAllAsync();
            return Ok(usuarios.Select(UsuarioResponseDto.De));
        }

        // GET: /usuarios/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuario = await _usuarioService.GetByIdAsync(id);

            if (usuario is null)
            {
                return NotFound(new { Mensagem = $"Usuário {id} não encontrado" });
            }

            return Ok(UsuarioResponseDto.De(usuario));
        }

        // POST: /usuarios/cadastro
        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastrar([FromBody] UsuarioCadastroDto dto)
        {
            if (dto.Senha != dto.ConfirmacaoSenha)
            {
                return BadRequest(new { Mensagem = "As senhas informadas não são idênticas" });
            }

            if (await _usuarioService.EmailJaExisteAsync(dto.Email))
            {
                return BadRequest(new { Mensagem = "Já existe um usuário cadastrado com este email" });
            }

            var usuario = await _usuarioService.CadastrarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, UsuarioResponseDto.De(usuario));
        }

        // POST: /usuarios/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDto dto)
        {
            var usuario = await _usuarioService.LoginAsync(dto);

            if (usuario is null)
            {
                return Unauthorized(new { Mensagem = "Email ou senha inválidos" });
            }

            return Ok(UsuarioResponseDto.De(usuario));
        }
    }
}
