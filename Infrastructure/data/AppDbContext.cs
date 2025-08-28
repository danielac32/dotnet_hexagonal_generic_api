using Microsoft.EntityFrameworkCore;
using api_generic.Domain.Entities; // ← Ahora usa el User del dominio
using api_generic.Domain.Constants;
using api_generic.Infrastructure.Services;


namespace api_generic.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {

        private readonly PasswordService _passwordService;
        public AppDbContext(DbContextOptions<AppDbContext> options, PasswordService passwordService) : base(options)
        { 
            _passwordService = passwordService;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplica configuraciones manuales o usa IEntityTypeConfiguration
            ConfigureUser(modelBuilder);
            ConfigureRole(modelBuilder);
            ConfigureTimestamps(modelBuilder);

           /* modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = RoleConstants.SuperAdmin },
                new Role { Id = 2, Name = RoleConstants.DepartmentAdmin },
                new Role { Id = 3, Name = RoleConstants.Editor },
                new Role { Id = 4, Name = RoleConstants.Viewer },
                new Role { Id = 5, Name = RoleConstants.Guest },
                new Role { Id = 6, Name = RoleConstants.User },
                new Role { Id = 7, Name = RoleConstants.Admin }
            );
            modelBuilder.Entity<Role>().HasData(
              new User
              {
                Email = "daniel@gmail.com",
                Name = "daniel quintero",
                Department = "dgtic",
                Password = _passwordService.Hash("123456"),
                Role = "SUPER_ADMIN",
                Position= "COORDINADOR",
                IsActive = true 
              }
            );*/

        }

        private void ConfigureUser(ModelBuilder builder)
        {
            builder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Department)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Position)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(e => e.Email).IsUnique();
            });
        }

        private void ConfigureRole(ModelBuilder builder)
        {
            builder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
            });
            
              
        }

        private void ConfigureTimestamps(ModelBuilder builder)
        {
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (entityType.ClrType.GetProperty("UpdatedAt") != null)
                {
                    builder.Entity(entityType.ClrType)
                        .Property("UpdatedAt")
                        .HasDefaultValueSql("DATETIME('now')")
                        .ValueGeneratedOnAddOrUpdate();
                }

                if (entityType.ClrType.GetProperty("CreatedAt") != null)
                {
                    builder.Entity(entityType.ClrType)
                        .Property("CreatedAt")
                        .HasDefaultValueSql("DATETIME('now')")
                        .ValueGeneratedOnAdd();
                }
            }
        }
    }
}