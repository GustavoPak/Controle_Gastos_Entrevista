using ControleGastos.Model.Exceptions;
using ControleGastos.Model.Models.Enums;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ControleGastos.Model.Models
{
    public class Transacao
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public TipoTransacao Tipo { get; set; }

        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public int PessoaId { get; set; }
        public Pessoa Pessoa { get; set; }

        public Transacao(int id, string descricao, decimal valor, TipoTransacao tipo)
        {
            ValidarTransacao(descricao, valor, tipo);
            Id = id;
        }

        internal Transacao() { }


        public void DefinirCategoria(int categoriaId)
        {
            CategoriaId = categoriaId;
        }

        public void DefinirPessoa(int pessoaId)
        {
            PessoaId = pessoaId;
        }

        public void ValidarTransacao(string descricao, decimal valor, TipoTransacao tipo)
        {
            EntityException.When(string.IsNullOrWhiteSpace(descricao), "Descrição não informada.");
            EntityException.When(valor <= 0, "Valor inválido.");
            EntityException.When(!Enum.IsDefined(typeof(TipoTransacao), tipo), "Tipo de transação inválido.");

            Descricao = descricao;
            Valor = valor;
            Tipo = tipo;
        }

       
    }
}
