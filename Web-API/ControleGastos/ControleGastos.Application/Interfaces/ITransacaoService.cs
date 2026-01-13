using ControleGastos.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.Interfaces
{
    public interface ITransacaoService
    {
        Task<IEnumerable<TransacaoDTO>> GetAllAsync();
        Task<TransacaoDTO> GetByIdAsync(int id);
        Task<CreateTransacaoDTO> CreateAsync(CreateTransacaoDTO transacaoDTO);
        Task<TransacaoDTO> UpdateAsync(TransacaoDTO transacaoDTO);
        Task<TransacaoDTO> DeleteAsync(int id);
    }
}
