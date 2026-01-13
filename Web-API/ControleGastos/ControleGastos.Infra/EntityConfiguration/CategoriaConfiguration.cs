using ControleGastos.Model;
using ControleGastos.Model.Models;
using ControleGastos.Model.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Infra.EntityConfiguration
{
    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Categoria> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Descricao)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(c => c.Finalidade)
                   .IsRequired();

            builder.HasData(
                new Categoria(1,"Salário",FinalidadeCategoria.Receita),
                new Categoria(2, "Alimentação", FinalidadeCategoria.Despesa),
                new Categoria(3, "Lazer", FinalidadeCategoria.Ambas)
            );
        }
    }
}
