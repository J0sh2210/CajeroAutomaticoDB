using Microsoft.AspNetCore.Mvc;
using CajeroAPI.Models;
using CajeroAPI.Repository;
using CajeroAPI.DTO;

namespace CajeroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentaBancariaController : Controller
    {
        private readonly CuentaBancariaRepository _repo;

        public CuentaBancariaController(CuentaBancariaRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CuentaBancariaDTO dto)
        {
            await _repo.InsertarCuenta(dto);
            return Ok("Cuenta creada");
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(CuentaBancariaUpdateDTO dto)
        {
            await _repo.ActualizarCuenta(dto);
            return Ok("Cuenta actualizada");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var data = await _repo.ObtenerCuenta(id);
            return Ok(data);
        }
    }
}
