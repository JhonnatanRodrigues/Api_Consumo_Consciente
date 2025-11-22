using Api_Consumo_Consciente.Contracts.Inputs.ConsumoDispositivos;

namespace Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.Registrar
{
    public interface IRegistrarConsumoDispositivoUseCase
    {
        Task ExecutarAsync(RegistrarConsumoDispositivoInput registrarConsumoDispositivoInput);
    }
}
