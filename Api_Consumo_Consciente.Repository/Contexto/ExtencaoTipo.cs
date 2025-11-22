using Api_Consumo_Consciente.Contracts.Bases;

namespace Api_Consumo_Consciente.Repository.Contexto
{
    public static class ExtencaoTipo
    {
        public static bool DevePularValidacaoTenant(this Type t)
        {
            var booleanos = new List<bool>()
            {
                typeof(IEntComum).IsAssignableFrom(t),
            };

            var resultado = booleanos.Aggregate((b1, b2) => b1 || b2);

            return resultado;
        }
    }
}
