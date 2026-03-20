using CajeroAPI.DTO;
using CajeroAPI.Models;
using CajeroAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CajeroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransaccionController : Controller
    {
        private readonly TransaccionRepository _repo;

        public TransaccionController(TransaccionRepository repo)
        {
            _repo = repo;
        }

        // Pide los datos en la API para el deposito
        [HttpPost("Deposito")]
        public async Task<IActionResult> Deposito([FromBody] DepositoDTO dto)
        {
            var resultado = await _repo.ProcesarDeposito( dto.IdCuenta, dto.IdUsuarioSistema, dto.Monto);

            return Ok(new
            {
                resultado.mensaje,
                resultado.exito
            });
        }

        // Pide los datos en la API para el Retiro
        [HttpPost("Retiro")]
        public async Task<IActionResult> Retiro([FromBody] RetiroDTO dto)
        {
            var resultado = await _repo.ProcesarRetiro(dto.IdCuenta, dto.IdUsuarioSistema, dto.Monto, dto.IdTarjeta);

            return Ok(new
            {
                resultado.mensaje,
                resultado.exito
            });
        }

        // Pide los datos en la API para el Cheque
        [HttpPost("Cheque")]
        public async Task<IActionResult> Cheque([FromBody] ChequeDTO dto)
        {
            var resultado = await _repo.ProcesarCheque(dto.IdCuenta, dto.IdUsuarioSistema, dto.Monto, dto.FechaCheque);

            return Ok(new
            {
                resultado.mensaje,
                resultado.exito
            });
        }

        // Pide los datos en la API para la Nota de Credito
        [HttpPost("NotaCredito")]
        public async Task<IActionResult> NotaCredito([FromBody] NotaCreditoDTO dto)
        {
            var resultado = await _repo.ProcesarNotaCredito(dto.IdCuenta, dto.IdUsuarioSistema, dto.Monto);

            return Ok(new
            {
                resultado.mensaje,
                resultado.exito
            });
        }

        // Pide los datos en la API para la Nota de DEbito
        [HttpPost("NotaDebito")]
        public async Task<IActionResult> NotaDebito([FromBody] NotaDebitoDTO dto)
        {
            var resultado = await _repo.ProcesarNotaDebito( dto.IdCuenta, dto.IdUsuarioSistema, dto.Monto, dto.IdTarjeta);

            return Ok(new
            {
                resultado.mensaje,
                resultado.exito
            });
        }

    }
}
