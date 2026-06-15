using Microsoft.EntityFrameworkCore;
using SistemaChamadoIA.Models.Entities;

namespace SistemaChamadoIA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Chamado> Chamados { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Anexo> Anexos { get; set; }
        public DbSet<ConfiguracaoEmail> ConfiguracoesEmail { get; set; }
        public DbSet<EmailProcessado> EmailProcessados { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chamado -> Solicitante
            modelBuilder.Entity<Chamado>()
                .HasOne(c => c.Solicitante)
                .WithMany(u => u.ChamadosComoSolicitante)
                .HasForeignKey(c => c.SolicitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Chamado -> Atendente
            modelBuilder.Entity<Chamado>()
                .HasOne(c => c.Atendente)
                .WithMany(u => u.ChamadosComoAtendente)
                .HasForeignKey(c => c.AtendenteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Chamado -> Departamento
            modelBuilder.Entity<Chamado>()
                .HasOne(c => c.Departamento)
                .WithMany(d => d.Chamados)
                .HasForeignKey(c => c.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Comentario -> Chamado
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Chamado)
                .WithMany(ch => ch.Comentarios)
                .HasForeignKey(c => c.ChamadoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Comentario -> Usuario
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Anexo -> Chamado
            modelBuilder.Entity<Anexo>()
                .HasOne(a => a.Chamado)
                .WithMany(ch => ch.Anexos)
                .HasForeignKey(a => a.ChamadoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Usuario -> Departamento
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Departamento)
                .WithMany(d => d.Usuarios)
                .HasForeignKey(u => u.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}