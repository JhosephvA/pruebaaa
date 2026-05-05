using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_HenryVentura.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_unitOfWork.Categorias.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var data = _unitOfWork.Categorias.GetById(id);
        return data == null ? NotFound() : Ok(data);
    }

    [HttpPost]
    public IActionResult Post(Categoria categoria)
    {
        _unitOfWork.Categorias.Add(categoria);
        _unitOfWork.SaveChanges();
        return Ok(categoria);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, Categoria categoria)
    {
        if (id != categoria.Categoriaid) return BadRequest();
        _unitOfWork.Categorias.Update(categoria);
        _unitOfWork.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _unitOfWork.Categorias.Delete(id);
        _unitOfWork.SaveChanges();
        return NoContent();
    }
}