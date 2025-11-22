namespace Api_Consumo_Consciente.Contracts.Outputs.ConsumoDispositivos
{
    public class VisaoGeral_ConsumoAnualOutput
    {
        public required string Mes { get; set; }
        public decimal ConsumoTotal_kWs { get; set; }
    }
}
