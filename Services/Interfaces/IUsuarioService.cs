using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario?> GetByEmailAsync(string email);
        Task<Usuario> CadastrarAsync(UsuarioCadastroDto dto);
        Task<Usuario?> LoginAsync(UsuarioLoginDto dto);
        Task<bool> EmailJaExisteAsync(string email);
    }
}
