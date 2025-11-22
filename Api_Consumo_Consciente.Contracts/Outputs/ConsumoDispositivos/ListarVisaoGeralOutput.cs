namespace Api_Consumo_Consciente.Contracts.Outputs.ConsumoDispositivos
{
    public class ListarVisaoGeralOutput
    {
        public decimal ConsumoTotalDoMes_kWs { get; set; }
        public decimal CustoTotalEstimadoDoMes { get; set; }

        public List<VisaoGeral_Dispositivo_ConsumoOutput> Dispositivos_consumos { get; set; } = [];
        public List<VisaoGeral_ConsumoAnualOutput> ConsumoAnual { get; set; } = [];
    }
}
