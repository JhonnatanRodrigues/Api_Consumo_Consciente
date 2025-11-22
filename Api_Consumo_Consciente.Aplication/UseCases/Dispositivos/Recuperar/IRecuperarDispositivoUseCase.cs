using Api_Consumo_Consciente.Contracts.Outputs.Dispositivos;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Recuperar
{
    public interface IRecuperarDispositivoUseCase
    {
        Task<RecuperarDispositivoOutput> ExecutarAsync(int id);
    }
}
