using TaskFlowApi.Data;
using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class ProjetoUsuarioService : IProjetoUsuarioService
    {
        private readonly AppDbContext _context;

        public ProjetoUsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjetoUsuario>> GetMembrosAsync(int idProjeto)
        {
            return await _context.ProjetosUsuarios
                .Where(pu => pu.IdProjeto == idProjeto)
                .ToListAsync();
        }

        // Um usuário é considerado Admin do projeto se for o criador dele
        // ou se tiver o papel "Admin" na tabela de membros (RNF3 do Requisito 04).
        public async Task<bool> EhAdminAsync(int idProjeto, int idUsuario)
        {
            var ehCriador = await _context.Projetos
                .AnyAsync(p => p.Id == idProjeto && p.IdUsuarioCriador == idUsuario);

            if (ehCriador)
            {
                return true;
            }

            return await _context.ProjetosUsuarios.AnyAsync(pu =>
                pu.IdProjeto == idProjeto &&
                pu.IdUsuario == idUsuario &&
                pu.PapelNoProjeto == "Admin");
        }

        public async Task<ProjetoUsuario?> AddMembroAsync(int idProjeto, ProjetoUsuarioDto dto)
        {
            var projeto = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == idProjeto);

            if (projeto is null)
            {
                return null;
            }

            var membro = new ProjetoUsuario
            {
                IdProjeto = idProjeto,
                IdUsuario = dto.IdUsuario,
                PapelNoProjeto = dto.PapelNoProjeto ?? "Membro"
            };

            await _context.ProjetosUsuarios.AddAsync(membro);
            await _context.SaveChangesAsync();

            return membro;
        }

        public async Task<bool> RemoveMembroAsync(int idProjeto, int idUsuario)
        {
            var projeto = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == idProjeto);

            // Impede que o criador do projeto seja removido (RNF4 do Requisito 04).
            if (projeto is not null && projeto.IdUsuarioCriador == idUsuario)
            {
                return false;
            }

            var membro = await _context.ProjetosUsuarios
                .FirstOrDefaultAsync(pu => pu.IdProjeto == idProjeto && pu.IdUsuario == idUsuario);

            if (membro is null)
            {
                return false;
            }

            _context.ProjetosUsuarios.Remove(membro);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
