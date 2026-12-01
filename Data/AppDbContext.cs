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
        public DbSet<Notificacao> Notificacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuarios: email único (RNF1 do Requisito 01)
            modelBuilder.Entity<Usuario>(e =>
            {
                e.Property(u => u.NomeCompleto).HasMaxLength(150);
                e.Property(u => u.Email).HasMaxLength(150);
                e.Property(u => u.SenhaHash).HasMaxLength(255);
                e.HasIndex(u => u.Email).IsUnique();
            });

            // Projetos: criador referencia Usuarios
            modelBuilder.Entity<Projeto>(e =>
            {
                e.Property(p => p.Nome).HasMaxLength(150);
                e.Property(p => p.Status).HasMaxLength(30);
                e.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(p => p.IdUsuarioCriador)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Tarefas: pertencem a um projeto e têm um responsável opcional
            modelBuilder.Entity<Tarefa>(e =>
            {
                e.Property(t => t.Titulo).HasMaxLength(150);
                e.Property(t => t.Status).HasMaxLength(30);
                e.Property(t => t.Prioridade).HasMaxLength(30);
                e.HasOne<Projeto>()
                    .WithMany()
                    .HasForeignKey(t => t.IdProjeto)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(t => t.IdUsuarioResponsavel)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Comentarios: pertencem a uma tarefa e têm um autor
            modelBuilder.Entity<Comentario>(e =>
            {
                e.HasOne<Tarefa>()
                    .WithMany()
                    .HasForeignKey(c => c.IdTarefa)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(c => c.IdUsuarioAutor)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ProjetosUsuarios: tabela associativa (chave composta)
            modelBuilder.Entity<ProjetoUsuario>(e =>
            {
                e.Property(pu => pu.PapelNoProjeto).HasMaxLength(30);
                e.HasOne<Projeto>()
                    .WithMany()
                    .HasForeignKey(pu => pu.IdProjeto)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(pu => pu.IdUsuario)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Notificacoes: geradas por menções (@) em comentários (Requisito 05)
            modelBuilder.Entity<Notificacao>(e =>
            {
                e.Property(n => n.Mensagem).HasMaxLength(255);
                e.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(n => n.IdUsuarioDestino)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne<Comentario>()
                    .WithMany()
                    .HasForeignKey(n => n.IdComentario)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
