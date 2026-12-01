using System.Text.RegularExpressions;
using TaskFlowApi.Data;
using TaskFlowApi.Dtos;
using TaskFlowApi.Entities;
using TaskFlowApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Services
{
    public class ComentarioService : IComentarioService
    {
        // Captura "@nome_usuario" (ignora "@" dentro de emails, ex.: joao@gmail.com)
        private static readonly Regex MencaoRegex =
            new(@"(?<![\p{L}\p{N}_.])@([\p{L}\p{N}_.\-]+)", RegexOptions.Compiled);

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
            var comentario = new Comentario
            {
                Texto = dto.Texto,
                IdTarefa = dto.IdTarefa,
                IdUsuarioAutor = dto.IdUsuarioAutor,
                DataHora = DateTime.Now
            };

            await _context.Comentarios.AddAsync(comentario);
            await _context.SaveChangesAsync();

            await GerarNotificacoesDeMencaoAsync(comentario);

            return comentario;
        }

        // Para cada "@nome_usuario" no texto, notifica o membro do projeto cujo
        // email começa com esse nome (parte antes do "@" do email).
        private async Task GerarNotificacoesDeMencaoAsync(Comentario comentario)
        {
            var mencoes = ExtrairMencoes(comentario.Texto);

            if (mencoes.Count == 0)
            {
                return;
            }

            var idProjeto = await _context.Tarefas
                .Where(t => t.Id == comentario.IdTarefa)
                .Select(t => (int?)t.IdProjeto)
                .FirstOrDefaultAsync();

            if (idProjeto is null)
            {
                return;
            }

            // Membros do projeto + criador (que conta como Admin mesmo sem registro na tabela de membros)
            var idsMembros = await _context.ProjetosUsuarios
                .Where(pu => pu.IdProjeto == idProjeto)
                .Select(pu => pu.IdUsuario)
                .ToListAsync();

            var idCriador = await _context.Projetos
                .Where(p => p.Id == idProjeto)
                .Select(p => (int?)p.IdUsuarioCriador)
                .FirstOrDefaultAsync();

            if (idCriador.HasValue)
            {
                idsMembros.Add(idCriador.Value);
            }

            // O autor não é notificado por mencionar a si mesmo
            var candidatos = await _context.Usuarios
                .Where(u => idsMembros.Contains(u.Id) && u.Id != comentario.IdUsuarioAutor)
                .ToListAsync();

            var nomeAutor = await _context.Usuarios
                .Where(u => u.Id == comentario.IdUsuarioAutor)
                .Select(u => u.NomeCompleto)
                .FirstOrDefaultAsync() ?? "Alguém";

            var notificacoes = candidatos
                .Where(u => mencoes.Contains(ObterApelido(u.Email)))
                .Select(u => new Notificacao
                {
                    IdUsuarioDestino = u.Id,
                    IdComentario = comentario.Id,
                    Mensagem = $"{nomeAutor} mencionou você em um comentário",
                    Lida = false,
                    DataHora = DateTime.Now
                })
                .ToList();

            if (notificacoes.Count == 0)
            {
                return;
            }

            await _context.Notificacoes.AddRangeAsync(notificacoes);
            await _context.SaveChangesAsync();
        }

        private static HashSet<string> ExtrairMencoes(string texto)
        {
            return MencaoRegex.Matches(texto)
                .Select(m => m.Groups[1].Value.TrimEnd('.', '-'))
                .Where(m => m.Length > 0)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        // "joao.silva@email.com" -> "joao.silva"
        private static string ObterApelido(string email)
        {
            return email.Split('@')[0];
        }
    }
}
