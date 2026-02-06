using Microsoft.EntityFrameworkCore;
using Solucoes.Models;

namespace Solucoes.Data
{
    public class SolucoesContext : DbContext
    {
        public SolucoesContext(DbContextOptions<SolucoesContext> options)
            : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Aluno>().ToTable("Alunos");
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Emprestimo>().ToTable("Emprestimos");
            modelBuilder.Entity<Gasto>().ToTable("Gastos");
            modelBuilder.Entity<Livro>().ToTable("Livros");
            modelBuilder.Entity<Produto>().ToTable("Produtos");
            modelBuilder.Entity<Tarefa>().ToTable("Tarefas");

        }
    }
}
