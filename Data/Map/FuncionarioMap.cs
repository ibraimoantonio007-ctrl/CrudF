using CrudF.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrudF.Data.Map
{
    public class FuncionarioMap : IEntityTypeConfiguration<funcionario>
    {
        public void Configure(EntityTypeBuilder<funcionario> builder)
        {

            builder.HasKey(x => x.Id);
            builder.Property(x => x.nome).IsRequired().HasMaxLength(255);
            builder.Property(x => x.cargo).IsRequired().HasMaxLength(20);
            builder.Property(x => x.departamento).IsRequired().HasMaxLength(20);
            builder.Property(x => x.salario).IsRequired();



        }
    }
}
