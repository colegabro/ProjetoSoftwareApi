using TaskFlowApi.Data;
using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class ProjetoService : IProjetoService
    {
        private readonly AppDbContext _context;

        public ProjetoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Projeto>> GetAllAsync()
        {
            return await _context.Projetos.ToListAsync();
        }

        public async Task<Projeto?> GetByIdAsync(int id)
        {
            return await _context.Projetos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Projeto> CreateAsync(ProjetoDto dto)
        {
            var projeto = new Projeto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                DataInicio = dto.DataInicio,
                DataTermino = dto.DataTermino,
                IdUsuarioCriador = dto.IdUsuarioCriador,
                Status = "Planejado"
            };

            await _context.Projetos.AddAsync(projeto);
            await _context.SaveChangesAsync();

            return projeto;
        }

        public async Task<bool> UpdateAsync(int id, ProjetoUpdateDto dto)
        {
            var projetoExistente = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == id);

            if (projetoExistente is null)
            {
                return false;
            }

            projetoExistente.Nome = dto.Nome;
            projetoExistente.Descricao = dto.Descricao;
            projetoExistente.DataInicio = dto.DataInicio;
            projetoExistente.DataTermino = dto.DataTermino;

            if (dto.Status is not null)
            {
                projetoExistente.Status = dto.Status;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var projetoExistente = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == id);

            if (projetoExistente is null)
            {
                return false;
            }

            // TODO: exigir confirmação explícita do usuário antes de excluir (RNF4 do Requisito 03).
            _context.Projetos.Remove(projetoExistente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
