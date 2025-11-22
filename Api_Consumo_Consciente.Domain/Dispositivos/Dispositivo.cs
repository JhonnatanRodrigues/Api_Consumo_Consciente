using Api_Consumo_Consciente.Contracts.Bases;

namespace Api_Consumo_Consciente.Domain.Dispositivos
{
    public class Dispositivo(string nome, string? descricao, string? urlImagem, string codigoExterno, int idUser) : IIdentificadorUser
    {
        public int Id { get; set; }
        public int IdUser { get; set; } = idUser;
        public string Nome { get; private set; } = SetNome(nome);
        public string? Descricao { get; private set; } = SetDescricao(descricao);
        public string? UrlImagem { get; private set; } = SetUrlImagem(urlImagem);
        public string CodigoExterno { get; private set; } = SetCodigoExterno(codigoExterno);

        private static string SetNome(string nome)
        {
            return nome;
        }
        private static string? SetDescricao(string? descricao)
        {
            return descricao;
        }
        private static string? SetUrlImagem(string? urlImagem)
        {
            return urlImagem;
        }
        private static string SetCodigoExterno(string codigoExterno)
        {
            return codigoExterno;
        }

        public void Alterar(string nome, string? descricao, string? urlImagem, string codigoExterno)
        {
            Nome = SetNome(nome);
            Descricao = SetDescricao(descricao);
            UrlImagem = SetUrlImagem(urlImagem);
            CodigoExterno = SetCodigoExterno(codigoExterno);
        }
    }
}
