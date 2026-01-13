using ControleGastos.Model.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ControleGastos.Application.DTOs
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MinLength(1)]
        [MaxLength(100)]
        public string Descricao { get; set; }
        [Required(ErrorMessage = "A finalidade é obrigatória")]
        public FinalidadeCategoria Finalidade { get; set; }
    }
}
