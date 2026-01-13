using AutoMapper;
using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using ControleGastos.Model.Interfaces;
using ControleGastos.Model.Models;

namespace ControleGastos.Application.Servjces
{
    public class TransacaoService : ITransacaoService
    {
        private readonly IMapper _mapper;
        private readonly ITransacaoRepository _transacaoRepository;

        public TransacaoService(IMapper mapper, ITransacaoRepository transacaoRepository)
        {
            _mapper = mapper;
            _transacaoRepository = transacaoRepository;
        }

        public async Task<CreateTransacaoDTO> CreateAsync(CreateTransacaoDTO transacaoDTO)
        {
            var transacaoEntity = _mapper.Map<Transacao>(transacaoDTO);
            await _transacaoRepository.Add(transacaoEntity);

            return transacaoDTO;
        }

        public async Task<TransacaoDTO> DeleteAsync(int id)
        {
            var transacaoEntity = await _transacaoRepository.GetById(id);
            await _transacaoRepository.Delete(transacaoEntity);

            return _mapper.Map<TransacaoDTO>(transacaoEntity);
        }

        public async Task<IEnumerable<TransacaoDTO>> GetAllAsync()
        {
            var transacoes = await _transacaoRepository.GetAll();
            return _mapper.Map<IEnumerable<TransacaoDTO>>(transacoes);
        }

        public async Task<TransacaoDTO> GetByIdAsync(int id)
        {
            var transacaoEntity = await _transacaoRepository.GetById(id);
            return _mapper.Map<TransacaoDTO>(transacaoEntity);
        }

        public async Task<TransacaoDTO> UpdateAsync(TransacaoDTO transacaoDTO)
        {
            var transacaoEntity = _mapper.Map<Transacao>(transacaoDTO);
            await _transacaoRepository.Update(transacaoEntity);
            return transacaoDTO;
        }
    }
}
