
using Microsoft.EntityFrameworkCore;
using projetointegradorAPI.Model;


namespace projetointegradorAPI.Data


{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

    }
}
