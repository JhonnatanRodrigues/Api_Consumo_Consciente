using Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.Registrar;
using Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.VisaoGeral;
using Api_Consumo_Consciente.Contracts.Inputs.ConsumoDispositivos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Consumo_Consciente.Controllers.ConsumoDispositivos
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class ConsumoDispositivoController(IVisaoGeralConsumoDispositivoUseCase visaoGeralConsumoDispositivoUseCase, IRegistrarConsumoDispositivoUseCase registrarConsumoDispositivoUseCase) : ControllerBase
    {
        private readonly IVisaoGeralConsumoDispositivoUseCase _visaoGeralConsumoDispositivoUseCase = visaoGeralConsumoDispositivoUseCase;
        private readonly IRegistrarConsumoDispositivoUseCase _registrarConsumoDispositivoUseCase = registrarConsumoDispositivoUseCase;

        [HttpPost("Registrar")]
        public async Task<IActionResult> AlterarDispositivo([FromBody] RegistrarConsumoDispositivoInput registrarConsumoDispositivoInput)
        {
            try
            {
                await _registrarConsumoDispositivoUseCase.ExecutarAsync(registrarConsumoDispositivoInput);

                return Ok($"Consumo registrado com sucesso.");
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }

        [HttpGet("VisaoGeral")]
        public async Task<IActionResult> ListarVisaoGeral()
        {
            try
            {
                var ret = await _visaoGeralConsumoDispositivoUseCase.ExecutarAsync();

                return Ok(ret);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }
    }
}
