using Api_Consumo_Consciente.Contracts.Inputs.Logins;
using Api_Consumo_Consciente.Contracts.Outputs.Logins;
using Api_Consumo_Consciente.Domain.Usuarios;
using Api_Consumo_Consciente.SharedKernel.Authentication;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;
using Microsoft.EntityFrameworkCore;

namespace Api_Consumo_Consciente.Aplication.UseCases.Logins
{
    public class LoginUseCase(IBaseRep<Usuario> repUsuario) : ILoginUseCase
    {
        private readonly IBaseRep<Usuario> _repUsuario = repUsuario;

        public async Task<LoginOutput> ExecuteAsync(LoginInput loginInput)
        {
            var usuario = await _repUsuario.Consulta.FirstOrDefaultAsync(p => p.UserLogin.ToLower() == loginInput.UsuarioLogin.ToLower()
                                                                && p.Senha == loginInput.Senha)
                                ?? throw new Exception("Usuário ou senha incorreta");

            var token = GenerateTokenService.GenerateToken($"{usuario.Id}");

            return new LoginOutput(token);
        }
    }
}
