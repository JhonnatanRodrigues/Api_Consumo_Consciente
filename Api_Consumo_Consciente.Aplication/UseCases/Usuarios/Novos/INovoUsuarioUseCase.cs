using Api_Consumo_Consciente.Contracts.Inputs.Usuarios;

namespace Api_Consumo_Consciente.Aplication.UseCases.Usuarios.Novos
{
    public interface INovoUsuarioUseCase
    {
        Task ExecutarAsync(CadastrarUsuarioInput dto);
    }
}
