using Api_Consumo_Consciente.Contracts.Inputs.Dispositivos;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Novos
{
    public interface INovoDispositivoUseCase
    {
        Task ExecutarAsync(NovoDispositivoInput novoDispositivoInput);
    }
}
