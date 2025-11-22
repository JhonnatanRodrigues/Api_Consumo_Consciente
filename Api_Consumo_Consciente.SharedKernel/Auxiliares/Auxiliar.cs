namespace Api_Consumo_Consciente.SharedKernel.Auxiliares
{
    public static class Auxiliar
    {
        public static DateTime AplicarDataHoraAtual(this DateTime ret)
        {

            DateTime dateTime = DateTime.UtcNow;
            TimeZoneInfo horaBrasilia = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(dateTime, horaBrasilia);
        }
    }
}
