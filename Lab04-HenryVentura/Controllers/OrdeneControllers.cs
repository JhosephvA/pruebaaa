using Lab04_HenryVentura.Models;
using Lab04_HenryVentura.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_HenryVentura.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdeneController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public OrdeneController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_unitOfWork.Ordenes.GetAll());

    [HttpPost]
    public IActionResult Post(Ordene orden)
    {
        _unitOfWork.Ordenes.Add(orden);
        _unitOfWork.SaveChanges();
        return Ok(orden);
    }
}