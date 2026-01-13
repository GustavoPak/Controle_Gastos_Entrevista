using ControleGastos.Model.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ControleGastos.Application.Interfaces;
using ControleGastos.Application.DTOs;
using ControleGastos.Model.Models;

namespace ControleGastos.Application.Servjces
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMapper _mapper;
        public CategoriaService(ICategoriaRepository categoriaRepository,IMapper mapper)
        {
            _categoriaRepository = categoriaRepository;
            _mapper = mapper;
        }

        public async Task<CreateCategoriaDTO> Add(CreateCategoriaDTO categoriaDTO)
        {
            var catE = _mapper.Map<Categoria>(categoriaDTO);
            await _categoriaRepository.Add(catE);
            return categoriaDTO;
        }

        public async Task<CategoriaDTO> Delete(int id)
        {
            var catE = await _categoriaRepository.GetById(id);
            if (catE == null)
                throw new Exception($"Categoria para o id: {id} não foi encontrada no banco de dados.");
            await _categoriaRepository.Delete(catE);

            return _mapper.Map<CategoriaDTO>(catE);
        }

        public async Task<IEnumerable<CategoriaDTO>> GetAll()
        {
            var categoriesEntity = await _categoriaRepository.GetAll();
            return _mapper.Map<IEnumerable<CategoriaDTO>>(categoriesEntity);
        }

        public async Task<CategoriaDTO> GetById(int id)
        {
            var categoryEntity = await _categoriaRepository.GetById(id);
            return _mapper.Map<CategoriaDTO>(categoryEntity);
        }

        public async Task<CategoriaDTO> Update(CategoriaDTO categoriaDTO)
        {
            var catE = _mapper.Map<Categoria>(categoriaDTO);
            await _categoriaRepository.Update(catE);
            return categoriaDTO;
        }
    }
}
