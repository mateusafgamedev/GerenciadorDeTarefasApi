using GerenciadorDeTarefasAPI.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefasAPI.Data
{
    public class AppDbContext : IdentityDbContext<UsuarioEntity, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options){}

        public DbSet<AtividadeEntity> Atividades => Set<AtividadeEntity>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AtividadeEntity>(entity =>
            {
                entity.ToTable("Atividades");
                entity.Property(a => a.Titulo).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Area).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(a => a.Detalhes).HasMaxLength(1000);
            });

            modelBuilder.Entity<UsuarioEntity>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.Property(u => u.Nome).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Sobrenome).IsRequired().HasMaxLength(100);
            });
        }
    }
}
