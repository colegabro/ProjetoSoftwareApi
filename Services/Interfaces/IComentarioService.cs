using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Services.Interfaces
{
    public interface IComentarioService
    {
        Task<IEnumerable<Comentario>> GetAllByTarefaAsync(int idTarefa);
        Task<Comentario> CreateAsync(ComentarioDto dto);
    }
}
