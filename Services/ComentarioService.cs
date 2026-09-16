using TaskFlowApi.Data;
using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class ComentarioService : IComentarioService
    {
        private readonly AppDbContext _context;

        public ComentarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comentario>> GetAllByTarefaAsync(int idTarefa)
        {
            // Ordem cronológica (mais antigo -> mais recente), conforme RNF2 do Requisito 05.
            return await _context.Comentarios
                .Where(c => c.IdTarefa == idTarefa)
                .OrderBy(c => c.DataHora)
                .ToListAsync();
        }

        public async Task<Comentario> CreateAsync(ComentarioDto dto)
        {
            // TODO: detectar menções "@nome_usuario" e gerar notificação (RNF2 do Requisito 05).
            var comentario = new Comentario
            {
                Texto = dto.Texto,
                IdTarefa = dto.IdTarefa,
                IdUsuarioAutor = dto.IdUsuarioAutor,
                DataHora = DateTime.Now
            };

            await _context.Comentarios.AddAsync(comentario);
            await _context.SaveChangesAsync();

            return comentario;
        }
    }
}
