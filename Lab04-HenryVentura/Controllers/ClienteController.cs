namespace Lab04_HenryVentura.Controllers;

using Microsoft.AspNetCore.Mvc;
using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;

[Route("api/[controller]")]
[ApiController]
public class ClienteController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/cliente
    [HttpGet]
    public IActionResult Get()
    {
        var clientes = _unitOfWork.Clientes.GetAll();
        return Ok(clientes);
    }

    // GET: api/cliente/5
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var cliente = _unitOfWork.Clientes.GetById(id);
        return cliente == null ? NotFound() : Ok(cliente);
    }

    // POST: api/cliente
    [HttpPost]
    public IActionResult Post([FromBody] Cliente cliente)
    {
        _unitOfWork.Clientes.Add(cliente);
        _unitOfWork.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = cliente.Clienteid }, cliente);
    }

    // PUT: api/cliente/5
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Cliente cliente)
    {
        if (id != cliente.Clienteid) return BadRequest();

        _unitOfWork.Clientes.Update(cliente);
        _unitOfWork.SaveChanges();

        return NoContent();
    }

    // DELETE: api/cliente/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _unitOfWork.Clientes.Delete(id);
        _unitOfWork.SaveChanges();

        return NoContent();
    }
}