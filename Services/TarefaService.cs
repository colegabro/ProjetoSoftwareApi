using TaskFlowApi.Data;
using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly AppDbContext _context;

        public TarefaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tarefa>> GetAllByProjetoAsync(int idProjeto)
        {
            return await _context.Tarefas
                .Where(t => t.IdProjeto == idProjeto)
                .ToListAsync();
        }

        public async Task<Tarefa?> GetByIdAsync(int id)
        {
            return await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Tarefa> CreateAsync(TarefaDto dto)
        {
            var tarefa = new Tarefa
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                Prioridade = dto.Prioridade ?? "Media",
                DataVencimento = dto.DataVencimento,
                IdProjeto = dto.IdProjeto,
                IdUsuarioResponsavel = dto.IdUsuarioResponsavel,
                Status = "A Fazer"
            };

            await _context.Tarefas.AddAsync(tarefa);
            await _context.SaveChangesAsync();

            return tarefa;
        }

        public async Task<bool> UpdateAsync(int id, TarefaUpdateDto dto)
        {
            var tarefaExistente = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);

            if (tarefaExistente is null)
            {
                return false;
            }

            tarefaExistente.Titulo = dto.Titulo;
            tarefaExistente.Descricao = dto.Descricao;
            tarefaExistente.DataVencimento = dto.DataVencimento;
            tarefaExistente.IdUsuarioResponsavel = dto.IdUsuarioResponsavel;

            if (dto.Prioridade is not null)
            {
                tarefaExistente.Prioridade = dto.Prioridade;
            }

            if (dto.Status is not null)
            {
                // TODO: emitir evento em tempo real para os membros do projeto (RNF3 do Requisito 02).
                tarefaExistente.Status = dto.Status;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tarefaExistente = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);

            if (tarefaExistente is null)
            {
                return false;
            }

            _context.Tarefas.Remove(tarefaExistente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
