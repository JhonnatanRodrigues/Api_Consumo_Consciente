namespace Api_Consumo_Consciente.Contracts.Outputs.Logins
{
    public class LoginOutput(string token)
    {
        public string Token { get; private set; } = token;
    }
}
