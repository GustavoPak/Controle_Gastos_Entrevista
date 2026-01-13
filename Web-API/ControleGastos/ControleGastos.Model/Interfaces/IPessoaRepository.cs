using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Model.Interfaces
{
    public interface IPessoaRepository
    {
        Task<IEnumerable<Pessoa>> GetAll();
        Task<Pessoa> GetById(int id);
        Task<Pessoa> Add(Pessoa pessoa);
        Task<Pessoa> Update(Pessoa pessoa);
        Task<Pessoa> Delete(int id);
    }
}
