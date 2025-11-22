namespace Api_Consumo_Consciente.Contracts.Outputs.Dispositivos
{
    public class RecuperarDispositivoOutput
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public string? Descricao { get; set; }
        public string? UrlImagem { get; set; }
        public required string CodigoExterno { get; set; }
    }
}
