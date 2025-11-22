using Api_Consumo_Consciente.SharedKernel.Authentication;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Api_Consumo_Consciente.SharedKernel.Middlewares
{
    public class UserMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task Invoke(HttpContext context, IUserContext tenantContext)
        {
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                await _next(context);
                return;
            }

            var bearer = context.Request.Headers.Authorization.FirstOrDefault()
                                ?? throw new Exception("Autenticação necessárioa para execução do proceso!");

            bearer = bearer.Substring(7);

            string secret = Settings.Secret;
            var key = Encoding.ASCII.GetBytes(secret);
            var handler = new JwtSecurityTokenHandler();
            var validations = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false
            };
            var claims = handler.ValidateToken(bearer, validations, out var tokenSecure);

            var objUser = claims.Identities.FirstOrDefault()?.FindFirst(Constantes.ClaimUserId);

            if (objUser?.Value == null || objUser.Value == "")
                throw new Exception("Usuario não autenticado!");

            // Exemplo: Pegando os valores do Header ou QueryString
            tenantContext.UserId = int.Parse(objUser.Value);

            await _next(context);
        }
    }
}
