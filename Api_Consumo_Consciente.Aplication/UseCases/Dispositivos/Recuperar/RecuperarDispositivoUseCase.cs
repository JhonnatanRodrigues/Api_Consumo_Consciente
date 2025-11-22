using Api_Consumo_Consciente.Contracts.Outputs.Dispositivos;
using Api_Consumo_Consciente.Domain.Dispositivos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Recuperar
{
    public class RecuperarDispositivoUseCase(IBaseRep<Dispositivo> repDispositivo) : IRecuperarDispositivoUseCase
    {
        private readonly IBaseRep<Dispositivo> _repDispositivo = repDispositivo;

        public async Task<RecuperarDispositivoOutput> ExecutarAsync(int id)
        {
            var dispositivo = _repDispositivo.Consulta.FirstOrDefault(p => p.Id == id)
                                ?? throw new Exception("Dispositivo não encontrado.");


            return new RecuperarDispositivoOutput
            {
                Id = dispositivo.Id,
                Nome = dispositivo.Nome,
                Descricao = dispositivo.Descricao,
                CodigoExterno = dispositivo.CodigoExterno,
                UrlImagem = dispositivo.UrlImagem
            };
        }
    }
}
