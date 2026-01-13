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
    public class TransacoesConfiguration : IEntityTypeConfiguration<Transacao>
    {
        public void Configure(EntityTypeBuilder<Transacao> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Descricao)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(t => t.Valor)
                   .HasPrecision(10, 2)
                   .IsRequired();

            builder.Property(t => t.Tipo)
                   .IsRequired();

            builder.HasOne(t => t.Categoria)
                   .WithMany(c => c.Transacoes)
                    .HasForeignKey(t => t.CategoriaId);

            builder.HasOne(t => t.Pessoa)
                   .WithMany(p => p.Transacoes)
                   .HasForeignKey(t => t.PessoaId);

            builder.HasData(
                    new Transacao
                {
                    Id = 1,
                    Descricao = "Salário mensal",
                    Valor = 3000m,
                    Tipo = TipoTransacao.Receita,
                    CategoriaId = 1,
                    PessoaId = 1
                },
                new Transacao
                {
                    Id = 2,
                    Descricao = "Mercado",
                    Valor = 450m,
                    Tipo = TipoTransacao.Despesa,
                    CategoriaId = 2,
                    PessoaId = 2
                },
                new Transacao
                {
                    Id = 3,
                    Descricao = "Cinema",
                    Valor = 60m,
                    Tipo = TipoTransacao.Despesa,
                    CategoriaId = 3,
                    PessoaId = 3
                }
            );
        }
    }
}
