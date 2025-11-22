namespace Api_Consumo_Consciente.Contracts.Inputs.Usuarios
{
    public class CadastrarUsuarioInput
    {
        public required string Nome { get; set; }
        public required string UserLogin { get; set; }
        public required string Senha { get; set; }

    }
}
