namespace Api_Consumo_Consciente.Contracts.Outputs.ConsumoDispositivos
{
    public class VisaoGeral_Dispositivo_ConsumoOutput
    {
        public string? UrlImagemDispositivo { get; set; }
        public required string NomeDispositivo { get; set; }
        public decimal Consumo_kWs { get; set; }
    }
}
