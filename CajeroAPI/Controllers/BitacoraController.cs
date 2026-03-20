using CajeroAPI.Repository;
using Microsoft.AspNetCore.Mvc;
using CajeroAPI.DTO;

namespace CajeroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BitacoraController : Controller
    {
        private readonly BitacoraRepository _repo;

        public BitacoraController(BitacoraRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("Bitacora")]
        public async Task<IActionResult> ObtenerBitacora([FromBody] BitacoraDTO Bitacora)
        {
            var data = await _repo.ObtenerBitacora(Bitacora);
            return Ok(data);
        }
    }
}
