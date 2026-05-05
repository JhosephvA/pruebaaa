namespace Lab04_HenryVentura.Controllers;

using Microsoft.AspNetCore.Mvc;
using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

[ApiController]
[Route("api/[controller]")]
public class DetallesordeneController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public DetallesordeneController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_unitOfWork.Detalles.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var data = _unitOfWork.Detalles.GetById(id);
        return data == null ? NotFound() : Ok(data);
    }

    [HttpPost]
    public IActionResult Post(Detallesorden detalle)
    {
        _unitOfWork.Detalles.Add(detalle);
        _unitOfWork.SaveChanges();
        return Ok(detalle);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, Detallesorden detalle)
    {
        if (id != detalle.Detalleid) return BadRequest();

        _unitOfWork.Detalles.Update(detalle);
        _unitOfWork.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _unitOfWork.Detalles.Delete(id);
        _unitOfWork.SaveChanges();

        return NoContent();
    }
}