using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoasController : ControllerBase
    {
        private readonly IPessoaService _pessoaService;

        public PessoasController(IPessoaService pessoaService)
        {
            _pessoaService = pessoaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPessoas()
        {
            var pessoas = await _pessoaService.GetAllAsync();
            if (pessoas == null || !pessoas.Any())
            {
                return NotFound();
            }
            return Ok(pessoas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPessoaById(int id)
        {
            var pessoa = await _pessoaService.GetByIdAsync(id);
            if (pessoa == null)
            {
                return NotFound();
            }
            return Ok(pessoa);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePessoa([FromBody] CreatePessoaDTO cpessoaDto)
        {
            if (cpessoaDto == null)
            {
                return BadRequest();
            }
            var createdPessoa = await _pessoaService.CreateAsync(cpessoaDto);
            return Ok(cpessoaDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePessoa(int id, [FromBody] PessoaDTO pessoaDto)
        {
            if (pessoaDto == null || pessoaDto.Id != id)
            {
                return BadRequest();
            }
            
            var updatedPessoa = await _pessoaService.UpdateAsync(pessoaDto);
            return Ok(updatedPessoa);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePessoa(int id)
        {
            var existingPessoa = await _pessoaService.GetByIdAsync(id);
            if (existingPessoa == null)
            {
                return NotFound();
            }
            var deletedPessoa = await _pessoaService.DeleteAsync(id);
            return Ok(deletedPessoa);
        }
    }
}
