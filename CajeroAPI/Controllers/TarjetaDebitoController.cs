using CajeroAPI.DTO;
using CajeroAPI.Models;
using CajeroAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CajeroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TarjetaDebitoController : Controller
    {
        private readonly TarjetaRepository _repo;

        public TarjetaDebitoController(TarjetaRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(TarjetaDTO dto)
        {
            await _repo.Insertar(dto);
            return Ok("Tarjeta creada");
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(TarjetaUpdateDTO dto)
        {
            await _repo.Actualizar(dto);
            return Ok("Tarjeta actualizada");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var data = await _repo.Obtener(id);
            return Ok(data);
        }
    }
}
