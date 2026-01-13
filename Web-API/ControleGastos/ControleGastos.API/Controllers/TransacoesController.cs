using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _transacaoService;

        public TransacoesController(ITransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTransacoes()
        {
            var transacoes = await _transacaoService.GetAllAsync();
            if (transacoes == null || !transacoes.Any())
            {
                return NotFound();
            }
            return Ok(transacoes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransacaoById(int id)
        {
            var transacao = await _transacaoService.GetByIdAsync(id);
            if (transacao == null)
            {
                return NotFound();
            }
            return Ok(transacao);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransacao([FromBody] CreateTransacaoDTO transacaoDto)
        {
            if (transacaoDto == null)
            {
                return BadRequest();
            }
            var createdTransacao = await _transacaoService.CreateAsync(transacaoDto);
            return Ok(createdTransacao);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransacao(int id, [FromBody] TransacaoDTO transacaoDto)
        {
            if (transacaoDto == null || transacaoDto.Id != id)
            {
                return BadRequest();
            }

            var updatedTransacao = await _transacaoService.UpdateAsync(transacaoDto);
            if (updatedTransacao == null)
            {
                return NotFound();
            }
            return Ok(updatedTransacao);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransacao(int id)
        {
            var deletedTransacao = await _transacaoService.DeleteAsync(id);
            if (deletedTransacao == null)
            {
                return NotFound();
            }
            return Ok(deletedTransacao);
        }
    }
}
