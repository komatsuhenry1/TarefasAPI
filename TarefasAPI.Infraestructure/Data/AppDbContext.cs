using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<User> Users { get; set; }

        // options recebe o valor definido para passar para o DbContext
        //options = {
        //Provider: SqlServer
        //ConnectionString: "Server=localhost;Database=TarefasDB;..."
        //}
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) // : base passa o valor para a classe pai (DbContext)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        }
    }
}
