using ControleGastos.Model.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Model.Interfaces
{
    public interface ITransacaoRepository
    {
        Task<IEnumerable<Transacao>> GetAll();
        Task<Transacao> GetById(int id);
        Task<Transacao> Add(Transacao transacao);
        Task<Transacao> Update(Transacao transacao);
        Task<Transacao> Delete(Transacao transacao);
    }
}
