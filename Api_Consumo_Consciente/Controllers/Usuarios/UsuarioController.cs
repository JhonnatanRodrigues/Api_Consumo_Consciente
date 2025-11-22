using Api_Consumo_Consciente.Aplication.UseCases.Usuarios.Novos;
using Api_Consumo_Consciente.Contracts.Inputs.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace Api_Consumo_Consciente.Controllers.Usuarios
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController(INovoUsuarioUseCase novoUsuarioUseCase) : ControllerBase
    {
        private readonly INovoUsuarioUseCase _novoUsuarioUseCase = novoUsuarioUseCase;

        [HttpPost]
        [Route("Novo")]
        public async Task<IActionResult> NovoUsuario([FromBody] CadastrarUsuarioInput cadastrarUsuarioInput)
        {
            try
            {
                await _novoUsuarioUseCase.ExecutarAsync(cadastrarUsuarioInput);

                return Ok($"Usuario '{cadastrarUsuarioInput.Nome}', cadastrado com sucesso");
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }
    }
}
