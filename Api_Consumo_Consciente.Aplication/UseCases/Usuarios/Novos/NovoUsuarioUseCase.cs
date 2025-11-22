using Api_Consumo_Consciente.Contracts.Inputs.Usuarios;
using Api_Consumo_Consciente.Domain.Usuarios;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;
using Microsoft.EntityFrameworkCore;

namespace Api_Consumo_Consciente.Aplication.UseCases.Usuarios.Novos
{
    public class NovoUsuarioUseCase(IBaseRep<Usuario> repUsuario) : INovoUsuarioUseCase
    {
        private readonly IBaseRep<Usuario> _repUsuario = repUsuario;

        public async Task ExecutarAsync(CadastrarUsuarioInput dto)
        {
            var novoUsuario = new Usuario(dto.Nome, dto.UserLogin, dto.Senha, null, 0);

            await UsuarioNovoValido(novoUsuario);

            await _repUsuario.DbSet.AddAsync(novoUsuario);
            await _repUsuario.SaveChangesAsync();
        }

        private async Task UsuarioNovoValido(Usuario novoUsuario)
        {
            var userLoginRepetido = await _repUsuario.Consulta.AnyAsync(p => p.UserLogin.ToLower() == novoUsuario.UserLogin.ToLower());
            if (userLoginRepetido)
                throw new Exception($"Usuario '{novoUsuario.UserLogin}' já está em uso!");
        }
    }
}
