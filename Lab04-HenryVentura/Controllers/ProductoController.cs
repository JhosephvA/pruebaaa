namespace Lab04_HenryVentura.Controllers;

using Microsoft.AspNetCore.Mvc;
using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

[Route("api/[controller]")]
[ApiController]
public class ProductoController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductoController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_unitOfWork.Productos.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var producto = _unitOfWork.Productos.GetById(id);
        return producto == null ? NotFound() : Ok(producto);
    }

    [HttpPost]
    public IActionResult Post(Producto producto)
    {
        _unitOfWork.Productos.Add(producto);
        _unitOfWork.SaveChanges();
        return Ok(producto);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, Producto producto)
    {
        if (id != producto.Productoid) return BadRequest();

        _unitOfWork.Productos.Update(producto);
        _unitOfWork.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _unitOfWork.Productos.Delete(id);
        _unitOfWork.SaveChanges();

        return NoContent();
    }
}