using Api_Consumo_Consciente.Contracts.Inputs.Dispositivos;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Alterar
{
    public interface IALterarDispositivoUseCase
    {
        Task ExecutarAsync(AlterarDispositivoInput alterarDispositivoInput);
    }
}
