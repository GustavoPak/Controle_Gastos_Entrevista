using ControleGastos.Model.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.DTOs
{
    public class CreateCategoriaDTO
    {
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MinLength(1)]
        [MaxLength(100)]
        public string Descricao { get; set; }
        [Required(ErrorMessage = "A finalidade é obrigatória")]
        public FinalidadeCategoria Finalidade { get; set; }
    }
}
