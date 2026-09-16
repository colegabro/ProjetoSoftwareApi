using TaskFlowApi.Data;
using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Usuarios.ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> EmailJaExisteAsync(string email)
        {
            return await _context.Usuarios.AnyAsync(u => u.Email == email);
        }

        public async Task<Usuario> CadastrarAsync(UsuarioCadastroDto dto)
        {
            // TODO: substituir por hash real (bcrypt) conforme RNF2 do Requisito 01.
            var senhaHash = HashSenhaTemporario(dto.Senha);

            var usuario = new Usuario
            {
                NomeCompleto = dto.NomeCompleto,
                Email = dto.Email,
                SenhaHash = senhaHash,
                DataCadastro = DateTime.Now
            };

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario?> LoginAsync(UsuarioLoginDto dto)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (usuario is null)
            {
                return null;
            }

            var senhaHash = HashSenhaTemporario(dto.Senha);

            return usuario.SenhaHash == senhaHash ? usuario : null;
        }

        // Placeholder simples apenas para a estrutura inicial do projeto.
        // Deverá ser substituído por BCrypt.Net na implementação definitiva do Requisito 01.
        private static string HashSenhaTemporario(string senha)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(senha);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
