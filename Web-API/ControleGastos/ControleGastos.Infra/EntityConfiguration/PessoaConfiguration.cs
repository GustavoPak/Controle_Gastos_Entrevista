using ControleGastos.Model;
using ControleGastos.Model.Models;
using ControleGastos.Model.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Infra.EntityConfiguration
{
    public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
    {
        //Configuração da entidade Pessoa no banco de dados
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(p => p.Idade).IsRequired();

            // Deleção em cascata para transações relacionadas
            builder.HasMany(p => p.Transacoes)
                   .WithOne(t => t.Pessoa)
                   .HasForeignKey(t => t.PessoaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Pessoa(1, "Joao", 30),
                new Pessoa(2, "Maria", 25),
                new Pessoa(3, "Pedro", 16)
            );
        }
    }
}
