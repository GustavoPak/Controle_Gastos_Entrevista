using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategorias()
        {
            var categorias = await _categoriaService.GetAll();

            if (categorias == null || !categorias.Any())
            {
                return NotFound();
            }

            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoriaById(int id)
        {
            var categoria = await _categoriaService.GetById(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return Ok(categoria);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategoria([FromBody] CreateCategoriaDTO categoriaDto)
        {
            if (categoriaDto == null)
            {
                return BadRequest();
            }
            var createdCategoria = await _categoriaService.Add(categoriaDto);
            return Ok(createdCategoria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategoria(int id, [FromBody] CategoriaDTO categoriaDto)
        {
            if (categoriaDto == null || categoriaDto.Id != id)
            {
                return BadRequest();
            }
            var updatedCategoria = await _categoriaService.Update(categoriaDto);
            return Ok(updatedCategoria);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var existingCategoria = await _categoriaService.GetById(id);
            if (existingCategoria == null)
            {
                return NotFound();
            }
            var deletedCategoria = await _categoriaService.Delete(id);
            return Ok(deletedCategoria);
        }

    }
}
