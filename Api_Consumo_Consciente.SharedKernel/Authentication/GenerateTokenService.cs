using Api_Consumo_Consciente.SharedKernel.Contextos;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Api_Consumo_Consciente.SharedKernel.Authentication
{
    public static class GenerateTokenService
    {
        public static string GenerateToken(string userId)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Settings.Secret);

            var tokenDrscriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(Constantes.ClaimUserId, userId)
                }),
                Expires = DateTime.UtcNow.AddHours(600),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDrscriptor);

            var ret = $"Bearer {tokenHandler.WriteToken(token)}";
            return ret;
        }
    }
}
