using ControleGastos.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.Interfaces
{
    public interface IPessoaService
    {
        Task<IEnumerable<PessoaDTO>> GetAllAsync();
        Task<PessoaDTO> GetByIdAsync(int id);
        Task<CreatePessoaDTO> CreateAsync(CreatePessoaDTO pessoaDto);
        Task<PessoaDTO> UpdateAsync(PessoaDTO pessoaDto);
        Task<PessoaDTO> DeleteAsync(int id);
    }
}
