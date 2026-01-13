using ControleGastos.Infra.Context;
using ControleGastos.Model;
using ControleGastos.Model.Interfaces;
using ControleGastos.Model.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Infra.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly AppDbContext _context;

        public TransacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Transacao> Add(Transacao transacao)
        {
            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();
            return transacao;
        }

        public async Task<Transacao> Delete(Transacao transacao)
        {
            _context.Transacoes.Remove(transacao);
            await _context.SaveChangesAsync();
            return transacao;
        }
        
        public async Task<IEnumerable<Transacao>> GetAll()
        {
            return await _context.Transacoes.ToListAsync();
        }

        public async Task<Transacao> GetById(int id)
        {
            return await _context.Transacoes.FindAsync(id);
        }

        public async Task<Transacao> Update(Transacao transacao)
        {
            _context.Transacoes.Update(transacao);
            await _context.SaveChangesAsync();
            return transacao;
        }
    }
}
