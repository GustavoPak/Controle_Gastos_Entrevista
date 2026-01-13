using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.DTOs
{
    public class PessoaDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório")]
        [MinLength(3,ErrorMessage = "Minimo 3 caracteres")]
        [MaxLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "A idade é obrigatória")]
        [Range(5, 120, ErrorMessage = "Idade deve ser entre 5 e 120 anos")]
        public int Idade { get; set; }
    }
}
