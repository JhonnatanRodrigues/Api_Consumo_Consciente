using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Alterar;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Listar;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Novos;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Recuperar;
using Api_Consumo_Consciente.Contracts.Inputs.Dispositivos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api_Consumo_Consciente.Controllers.Dispositivos
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class DispositivoController(INovoDispositivoUseCase novoDispositivoUseCase, 
                                       IALterarDispositivoUseCase alterarDispositivoUseCase, 
                                       IListarDispositivoUseCase listarDispositivoUseCase, 
                                       IRecuperarDispositivoUseCase recuperarDispositivoUseCase) : ControllerBase
    {
        private readonly INovoDispositivoUseCase _novoDispositivoUseCase = novoDispositivoUseCase;
        private readonly IALterarDispositivoUseCase _alterarDispositivoUseCase = alterarDispositivoUseCase;
        private readonly IListarDispositivoUseCase _listarDispositivoUseCase = listarDispositivoUseCase;
        private readonly IRecuperarDispositivoUseCase _recuperarDispositivoUseCase = recuperarDispositivoUseCase;


        [HttpPost(Name = "Novo")]
        public async Task<IActionResult> NovoDispositivo([FromBody] NovoDispositivoInput novoDispositivoInput)
        {
            try
            {
                await _novoDispositivoUseCase.ExecutarAsync(novoDispositivoInput);

                return Ok($"Dispositivo '{novoDispositivoInput.Nome}' cadastrado.");
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }

        [HttpPut(Name = "Alterar")]
        public async Task<IActionResult> AlterarDispositivo([FromBody] AlterarDispositivoInput alterarDispositivoInput)
        {
            try
            {
                await _alterarDispositivoUseCase.ExecutarAsync(alterarDispositivoInput);

                return Ok($"Dispositivo '{alterarDispositivoInput.Nome}' alterado.");
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }

        [HttpGet(Name = "Listar")]
        public async Task<IActionResult> ListarDispositivos()
        {
            try
            {
                var ret = await _listarDispositivoUseCase.ExecutarAsync();

                return Ok(ret);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> RecuperarDispositivo([FromRoute] int id)
        {
            try
            {
                var ret = await _recuperarDispositivoUseCase.ExecutarAsync(id);

                return Ok(ret);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }
    }
}
