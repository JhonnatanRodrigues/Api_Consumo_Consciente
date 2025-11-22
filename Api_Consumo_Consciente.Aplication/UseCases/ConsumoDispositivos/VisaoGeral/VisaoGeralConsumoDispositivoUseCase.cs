using Api_Consumo_Consciente.Contracts.Outputs.ConsumoDispositivos;
using Api_Consumo_Consciente.Domain.ConsumoDispositivos;
using Api_Consumo_Consciente.Domain.Usuarios;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.VisaoGeral
{
    public class VisaoGeralConsumoDispositivoUseCase(IBaseRep<ConsumoDispositivo> repConsumoDispositivo,
                                                    IUserContext userContext,
                                                    IBaseRep<Usuario> repUsuario) : IVisaoGeralConsumoDispositivoUseCase
    {
        private readonly IBaseRep<ConsumoDispositivo> _repConsumoDispositivo = repConsumoDispositivo;
        private readonly IUserContext _userContext = userContext;
        private readonly IBaseRep<Usuario> _repUsuario = repUsuario;


        public async Task<ListarVisaoGeralOutput> ExecutarAsync()
        {
            var consumoPorDispositivo = await ObterConsumoPorDispositivoNoMesAsync();
            var consumoAnual = await ObterConsumoAnualAsync();
            var totalMensal = await ObterConsumoTotalDoMesAsync();
            var valorTotal = await ObterValorConsumoTotalDoMesAsync(totalMensal);

            return new ListarVisaoGeralOutput
            {
                Dispositivos_consumos = consumoPorDispositivo,
                ConsumoAnual = consumoAnual,
                ConsumoTotalDoMes_kWs = totalMensal,
                CustoTotalEstimadoDoMes = valorTotal
            };
        }

        private async Task<List<VisaoGeral_Dispositivo_ConsumoOutput>> ObterConsumoPorDispositivoNoMesAsync()
        {
            var now = DateTime.Now;

            var consumos = await _repConsumoDispositivo.Consulta.Where(cd => cd.DataHoraRegistrado.Month == now.Month && cd.DataHoraRegistrado.Year == now.Year).ToListAsync();

            var resultado = consumos
                .GroupBy(cd => cd.CodigoDispositivo)
                .Select(grupo => new VisaoGeral_Dispositivo_ConsumoOutput
                {
                    NomeDispositivo = grupo.First().Dispositivo.Nome,
                    UrlImagemDispositivo = grupo.First().Dispositivo.UrlImagem,
                    Consumo_kWs = grupo.Sum(x => x.ConsumoKws)
                })
                .ToList();

            return resultado;
        }

        private async Task<List<VisaoGeral_ConsumoAnualOutput>> ObterConsumoAnualAsync()
        {
            var anoAtual = DateTime.Now.Year;
            var cultura = new CultureInfo("pt-BR");

            var consumos = await _repConsumoDispositivo
                .Consulta
                .Where(cd => cd.DataHoraRegistrado.Year == anoAtual)
                .ToListAsync();

            var resultado = consumos
                .GroupBy(cd => cd.DataHoraRegistrado.Month)
                .OrderBy(g => g.Key)
                .Select(g => new VisaoGeral_ConsumoAnualOutput
                {
                    Mes = cultura.DateTimeFormat.GetAbbreviatedMonthName(g.Key).Substring(0, 1).ToUpper() +
                          cultura.DateTimeFormat.GetAbbreviatedMonthName(g.Key).Substring(1).ToLower(),
                    ConsumoTotal_kWs = g.Sum(x => x.ConsumoKws)
                })
                .ToList();

            return resultado;
        }

        private async Task<decimal> ObterConsumoTotalDoMesAsync()
        {
            var now = DateTime.Now;

            var total = await _repConsumoDispositivo.Consulta.Where(cd => cd.DataHoraRegistrado.Month == now.Month && cd.DataHoraRegistrado.Year == now.Year).SumAsync(cd => cd.ConsumoKws);

            return Math.Round(total, 2);
        }

        private async Task<decimal> ObterValorConsumoTotalDoMesAsync(decimal consumoTotalDoMes)
        {
            var valorUn = (await _repUsuario.Consulta.FirstOrDefaultAsync(p => p.Id == _userContext.UserId))?.TarifaKws
                                ?? throw new Exception("Falha ao buscar o valor UN da taxa de luz.");

            return Math.Round((valorUn * consumoTotalDoMes), 2);
        }
    }
}
