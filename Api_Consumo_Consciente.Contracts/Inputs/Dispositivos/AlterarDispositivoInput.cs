using System.ComponentModel.DataAnnotations;

namespace Api_Consumo_Consciente.Contracts.Inputs.Dispositivos
{
    public class AlterarDispositivoInput
    {
        [Required(ErrorMessage = "nem um dispositivo foi encontrado para alterar.")]
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome do dispositivo é obrigatório.")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "O código externo é obrigatório. Você pode obtê-lo acessando a rede Wi-Fi do equipamento de captura de energia.")]
        public required string CodigoExterno { get; set; }
        public string? Descricao { get; set; }
        public string? UrlImagem { get; set; }
    }
}
