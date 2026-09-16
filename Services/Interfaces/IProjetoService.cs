using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Services.Interfaces
{
    public interface IProjetoService
    {
        Task<IEnumerable<Projeto>> GetAllAsync();
        Task<Projeto?> GetByIdAsync(int id);
        Task<Projeto> CreateAsync(ProjetoDto dto);
        Task<bool> UpdateAsync(int id, ProjetoUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
