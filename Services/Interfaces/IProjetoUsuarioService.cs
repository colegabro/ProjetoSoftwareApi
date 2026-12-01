using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Services.Interfaces
{
    public interface IProjetoUsuarioService
    {
        Task<IEnumerable<ProjetoUsuario>> GetMembrosAsync(int idProjeto);
        Task<bool> EhAdminAsync(int idProjeto, int idUsuario);
        Task<ProjetoUsuario?> AddMembroAsync(int idProjeto, ProjetoUsuarioDto dto);
        Task<bool> RemoveMembroAsync(int idProjeto, int idUsuario);
    }
}
