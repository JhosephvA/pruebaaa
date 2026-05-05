namespace Lab04_HenryVentura.Controllers;

using Microsoft.AspNetCore.Mvc;
using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

[ApiController]
[Route("api/[controller]")]
public class PagoController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public PagoController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_unitOfWork.Pagos.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var data = _unitOfWork.Pagos.GetById(id);
        return data == null ? NotFound() : Ok(data);
    }

    [HttpPost]
    public IActionResult Post(Pago pago)
    {
        _unitOfWork.Pagos.Add(pago);
        _unitOfWork.SaveChanges();
        return Ok(pago);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, Pago pago)
    {
        if (id != pago.Pagoid) return BadRequest();

        _unitOfWork.Pagos.Update(pago);
        _unitOfWork.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _unitOfWork.Pagos.Delete(id);
        _unitOfWork.SaveChanges();

        return NoContent();
    }
}