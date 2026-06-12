using Microsoft.EntityFrameworkCore;
using GerenciadorPessoas.Models;

namespace GerenciadorPessoas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }
    }
}