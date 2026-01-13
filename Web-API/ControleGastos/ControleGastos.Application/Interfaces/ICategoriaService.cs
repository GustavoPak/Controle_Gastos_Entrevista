using ControleGastos.Application.DTOs;
using ControleGastos.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDTO>> GetAll();
        Task<CategoriaDTO> GetById(int id);
        Task<CreateCategoriaDTO> Add(CreateCategoriaDTO categoriaDTO);
        Task<CategoriaDTO> Update(CategoriaDTO categoriaDTO);
        Task<CategoriaDTO> Delete(int id);
    }
}
