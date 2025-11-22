using Api_Consumo_Consciente.Contracts.Inputs.Logins;
using Api_Consumo_Consciente.Contracts.Outputs.Logins;

namespace Api_Consumo_Consciente.Aplication.UseCases.Logins
{
    public interface ILoginUseCase
    {
        Task<LoginOutput> ExecuteAsync(LoginInput loginInput);
    }
}
