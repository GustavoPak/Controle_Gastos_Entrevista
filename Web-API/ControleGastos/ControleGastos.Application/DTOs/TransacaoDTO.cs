using ControleGastos.Model;
using ControleGastos.Model.Models;
using ControleGastos.Model.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.DTOs
{
    public class TransacaoDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MinLength(1,ErrorMessage = "minimo 3 caracteres")]
        [MaxLength(100, ErrorMessage = "máximo 100 caracteres")]
        public string Descricao { get; set; }
        [Required(ErrorMessage = "O valor é obrigatório")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Valor { get; set; }
        [Required(ErrorMessage = "O tipo é obrigatorio")]
        public TipoTransacao Tipo { get; set; }
        [Required(ErrorMessage = "Categoria é obrigatória")]
        public int CategoriaId { get; set; }
        [Required(ErrorMessage = "A pessoa é obrigatória")]
        public int PessoaId { get; set; }
    }
}
