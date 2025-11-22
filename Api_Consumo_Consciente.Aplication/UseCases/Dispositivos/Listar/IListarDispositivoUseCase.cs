using Api_Consumo_Consciente.Contracts.Outputs.Dispositivos;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Listar
{
    public interface IListarDispositivoUseCase
    {
        Task<List<ListarDispositivoOutput>> ExecutarAsync();
    }
}
