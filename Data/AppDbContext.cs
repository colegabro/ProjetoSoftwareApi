using TaskFlowApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Projeto> Projetos { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<ProjetoUsuario> ProjetosUsuarios { get; set; }
    }
}
