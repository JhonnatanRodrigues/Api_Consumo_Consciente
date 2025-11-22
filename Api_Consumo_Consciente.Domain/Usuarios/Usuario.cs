using Api_Consumo_Consciente.Contracts.Bases;

namespace Api_Consumo_Consciente.Domain.Usuarios
{
    public class Usuario(string nome, string userLogin, string senha, string? urlImagem, decimal tarifaKws) : IEntComum
    {
        public int Id { get; set; }
        public string Nome { get; private set; } = SetNome(nome);
        public string UserLogin { get; private set; } = SetUser(userLogin);
        public string Senha { get; private set; } = SetSenha(senha);
        public string? UrlImagem { get; private set; } = urlImagem;
        public decimal TarifaKws { get; private set; } = tarifaKws;


        private static string SetSenha(string senha)
        {
            if (senha.Length == 0)
                throw new Exception("A senha é obrigatoria e não foi informada!");

            return senha;
        }
        private static string SetNome(string nome)
        {
            if (nome.Length == 0)
                throw new Exception("O nome é obrigatoria e não foi informado!");

            return nome;
        }
        private static string SetUser(string userLogin)
        {
            if (userLogin.Length == 0)
                throw new Exception("O usuario é obrigatoria e não foi informado!");

            return userLogin;
        }
    }
}
