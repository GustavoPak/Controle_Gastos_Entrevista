using ControleGastos.Model.Exceptions;
using ControleGastos.Model.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Model.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public FinalidadeCategoria Finalidade { get; set; }

        public IEnumerable<Transacao> Transacoes { get; set; }

        public Categoria(string descricao, FinalidadeCategoria finalidade)
        {
            ValidarCategoria(descricao, finalidade);
        }

        public Categoria(int id, string descricao, FinalidadeCategoria finalidade)
        {
            ValidarCategoria(descricao, finalidade);
            Id = id;
        }

        public void ValidarCategoria(string descricao, FinalidadeCategoria finalidade)
        {
            EntityException.When(string.IsNullOrEmpty(descricao), "Descrição não informada.");
            EntityException.When(descricao.Length < 3, "Descrição deve conter no mínimo 3 caracteres.");
            EntityException.When(!Enum.IsDefined(typeof(FinalidadeCategoria), finalidade), "Finalidade inválida.");

            Descricao = descricao;
            Finalidade = finalidade;
        }
    }
}
