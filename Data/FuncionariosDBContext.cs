
using CrudF.Data.Map;
using CrudF.Models;
using Microsoft.EntityFrameworkCore;
namespace CrudF.Data

{
    public class FuncionariosDBContext:DbContext
    {

        public FuncionariosDBContext (DbContextOptions<FuncionariosDBContext>options)
            :base()
        {

        }

        public DbSet<funcionario> funcionarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfiguration(new FuncionarioMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
