using Api_Consumo_Consciente.Contracts.Outputs.ConsumoDispositivos;

namespace Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.VisaoGeral
{
    public interface IVisaoGeralConsumoDispositivoUseCase
    {
        Task<ListarVisaoGeralOutput> ExecutarAsync();
    }
}
