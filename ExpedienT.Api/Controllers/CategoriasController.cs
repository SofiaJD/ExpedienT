using ExpedienT.Api.Services;
using ExpedienT.Core.DTOs.Categorias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _categoriaService;

    public CategoriasController(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerCategorias()
    {
        var categorias = await _categoriaService.ObtenerCategoriasAsync();

        return Ok(categorias);
    }

    [HttpGet("{idCategoria:int}")]
    public async Task<IActionResult> ObtenerCategoriaPorId(int idCategoria)
    {
        if (idCategoria <= 0)
            return BadRequest("El identificador de la categoría no es válido.");

        var categoria = await _categoriaService.ObtenerCategoriaPorIdAsync(idCategoria);

        if (categoria is null)
            return NotFound("La categoría solicitada no existe.");

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> CrearCategoria(
        [FromBody] CrearCategoriaDto datos)
    {
        var idCategoria = await _categoriaService.CrearCategoriaAsync(datos);

        var categoria = await _categoriaService.ObtenerCategoriaPorIdAsync(idCategoria);

        return CreatedAtAction(
            nameof(ObtenerCategoriaPorId),
            new { idCategoria },
            categoria
        );
    }

    [HttpPut("{idCategoria:int}")]
    public async Task<IActionResult> ActualizarCategoria(
        int idCategoria,
        [FromBody] ActualizarCategoriaDto datos)
    {
        if (idCategoria <= 0)
            return BadRequest("El identificador de la categoría no es válido.");

        var actualizado = await _categoriaService.ActualizarCategoriaAsync(idCategoria, datos);

        if (!actualizado)
            return NotFound("La categoría solicitada no existe.");

        return NoContent();
    }
}