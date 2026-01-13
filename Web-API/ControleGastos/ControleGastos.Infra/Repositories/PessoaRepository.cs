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
    public class PessoaRepository : IPessoaRepository
    {
        private readonly AppDbContext _context;

        public PessoaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pessoa> Add(Pessoa pessoa)
        {
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();
            return pessoa;
        }

        public async Task<Pessoa> Delete(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();
            return pessoa;
        }

        public async Task<IEnumerable<Pessoa>> GetAll()
        {
            return await _context.Pessoas.ToListAsync();
        }

        public async Task<Pessoa> GetById(int id)
        {
            return await _context.Pessoas.FindAsync(id);
        }

        public async Task<Pessoa> Update(Pessoa pessoa)
        {
            _context.Pessoas.Update(pessoa);
            await _context.SaveChangesAsync();
            return pessoa;
        }
    }
}
