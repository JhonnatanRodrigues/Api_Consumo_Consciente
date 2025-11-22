using Api_Consumo_Consciente.Aplication.UseCases.Logins;
using Api_Consumo_Consciente.Contracts.Inputs.Logins;
using Microsoft.AspNetCore.Mvc;

namespace Api_Consumo_Consciente.Controllers.Logins
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController(ILoginUseCase loginUseCase) : ControllerBase
    {
        private readonly ILoginUseCase _loginUseCase = loginUseCase;

        [HttpPost(Name= "Login")]
        public async Task<IActionResult> Login([FromBody] LoginInput loginInput)
        {
            try
            {
                var ret = await _loginUseCase.ExecuteAsync(loginInput);



                return Ok(ret);
            }
            catch (Exception ex)
            {
                return Problem(title: "Erro interno", detail: ex.Message);
            }
        }
    }
}
