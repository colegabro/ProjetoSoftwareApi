using TaskFlowApi.Data;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class NotificacaoService : INotificacaoService
    {
        private readonly AppDbContext _context;

        public NotificacaoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificacao>> GetByUsuarioAsync(int idUsuario, bool apenasNaoLidas)
        {
            var query = _context.Notificacoes.Where(n => n.IdUsuarioDestino == idUsuario);

            if (apenasNaoLidas)
            {
                query = query.Where(n => !n.Lida);
            }

            // Mais recentes primeiro
            return await query.OrderByDescending(n => n.DataHora).ToListAsync();
        }
    }
}
