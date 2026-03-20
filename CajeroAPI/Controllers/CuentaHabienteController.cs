using Microsoft.AspNetCore.Mvc;
using CajeroAPI.Repository;
using CajeroAPI.DTO;

namespace CajeroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentaHabienteController : Controller
    {
        private readonly CuentaHabienteRepository _repo;

        public CuentaHabienteController(CuentaHabienteRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CuentaHabienteCreateDTO dto)
        {
            await _repo.Insertar(dto);
            return Ok("CuentaHabiente creado");
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(CuentaHabienteUpdateDTO dto)
        {
            await _repo.Actualizar(dto);
            return Ok("Actualizado");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var data = await _repo.Obtener(id);
            return Ok(data);
        }
    }
}
