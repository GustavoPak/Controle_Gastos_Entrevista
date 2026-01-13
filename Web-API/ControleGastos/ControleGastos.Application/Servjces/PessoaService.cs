using AutoMapper;
using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using ControleGastos.Model;
using ControleGastos.Model.Interfaces;
using ControleGastos.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleGastos.Application.Servjces
{
    public class PessoaService : IPessoaService
    {
        private readonly IPessoaRepository _pessoaRepository;
        private readonly IMapper _mapper;
        public PessoaService(IPessoaRepository pessoaRepository, IMapper mapper)
        {
            _pessoaRepository = pessoaRepository;
            _mapper = mapper;
        }

        public async Task<CreatePessoaDTO> CreateAsync(CreatePessoaDTO pessoaDto)
        {
            var pessoaEntity = _mapper.Map<Pessoa>(pessoaDto);
            await _pessoaRepository.Add(pessoaEntity);
            return pessoaDto;
        }

        public async Task<PessoaDTO> DeleteAsync(int id)
        {
           var pessoa = await _pessoaRepository.GetById(id);
           await _pessoaRepository.Delete(pessoa.Id);
           return _mapper.Map<PessoaDTO>(pessoa);

        }

        public async Task<IEnumerable<PessoaDTO>> GetAllAsync()
        {
            var pessoaE = await _pessoaRepository.GetAll();
            return _mapper.Map<IEnumerable<PessoaDTO>>(pessoaE);
        }

        public async Task<PessoaDTO> GetByIdAsync(int id)
        {
            var pessoa =  await _pessoaRepository.GetById(id);
            return _mapper.Map<PessoaDTO>(pessoa);
        }

        public async Task<PessoaDTO> UpdateAsync(PessoaDTO pessoaDto)
        {
            var pessoaE = _mapper.Map<Pessoa>(pessoaDto);
            await _pessoaRepository.Update(pessoaE);
            return pessoaDto;
        }
    }
}
