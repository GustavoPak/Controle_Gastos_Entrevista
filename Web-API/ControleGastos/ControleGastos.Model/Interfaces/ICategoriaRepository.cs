using ControleGastos.Model.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleGastos.Model.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAll();
        Task<Categoria> GetById(int id);
        Task<Categoria> Add(Categoria categoria);
        Task<Categoria> Update(Categoria categoria);
        Task<Categoria> Delete(Categoria categoria);
    }
}
