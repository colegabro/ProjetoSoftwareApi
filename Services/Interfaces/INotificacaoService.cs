using TaskFlowApi.Entities;

namespace TaskFlowApi.Services.Interfaces
{
    public interface INotificacaoService
    {
        Task<IEnumerable<Notificacao>> GetByUsuarioAsync(int idUsuario, bool apenasNaoLidas);
    }
}
