namespace Api_Consumo_Consciente.Contracts.Inputs.ConsumoDispositivos
{
    public class RegistrarConsumoDispositivoInput
    {
        public decimal ConsumoKws { get; set; }
        public string CodigoDispositivoExterno { get; set; } = "";
    }
}
