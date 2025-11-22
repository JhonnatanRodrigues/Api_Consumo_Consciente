using Api_Consumo_Consciente.Contracts.Outputs.Dispositivos;
using Api_Consumo_Consciente.Domain.Dispositivos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Listar
{
    public class ListarDispositivoUseCase(IBaseRep<Dispositivo> repDispositivo) : IListarDispositivoUseCase
    {
        private readonly IBaseRep<Dispositivo> _repDispositivo = repDispositivo;

        public async Task<List<ListarDispositivoOutput>> ExecutarAsync()
        {
            List<ListarDispositivoOutput> dispositivos = [.._repDispositivo.Consulta.OrderBy(p => p.Nome).ToList().Select(p => new ListarDispositivoOutput
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                CodigoExterno = p.CodigoExterno,
                UrlImagem = p.UrlImagem
            })];


            return dispositivos ?? [];
        }
    }
}
