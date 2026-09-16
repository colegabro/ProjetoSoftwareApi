using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Services.Interfaces
{
    public interface ITarefaService
    {
        Task<IEnumerable<Tarefa>> GetAllByProjetoAsync(int idProjeto);
        Task<Tarefa?> GetByIdAsync(int id);
        Task<Tarefa> CreateAsync(TarefaDto dto);
        Task<bool> UpdateAsync(int id, TarefaUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
