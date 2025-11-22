using Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.Registrar;
using Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.VisaoGeral;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Alterar;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Listar;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Novos;
using Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Recuperar;
using Api_Consumo_Consciente.Aplication.UseCases.Logins;
using Api_Consumo_Consciente.Aplication.UseCases.Usuarios.Novos;
using Api_Consumo_Consciente.Repository.Contexto.Interceptors;
using Api_Consumo_Consciente.Repository.Repositorios.Bases;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;

namespace Api_Consumo_Consciente.Configs
{
    public static class IDI
    {
        public static void IdiManual(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IUserContext, UserContext>();
            builder.Services.AddScoped<SessionSaveChangesInterceptor>();



            builder.Services.AddScoped(typeof(IBaseRep<>), typeof(BaseRep<>));
            builder.Services.AddScoped<INovoUsuarioUseCase, NovoUsuarioUseCase>();
            builder.Services.AddScoped<ILoginUseCase, LoginUseCase>();
            builder.Services.AddScoped<INovoDispositivoUseCase, NovoDispositivoUseCase>();
            builder.Services.AddScoped<IALterarDispositivoUseCase, ALterarDispositivoUseCase>();
            builder.Services.AddScoped<IListarDispositivoUseCase, ListarDispositivoUseCase>();
            builder.Services.AddScoped<IRecuperarDispositivoUseCase, RecuperarDispositivoUseCase>();
            builder.Services.AddScoped<IRegistrarConsumoDispositivoUseCase, RegistrarConsumoDispositivoUseCase>();
            builder.Services.AddScoped<IVisaoGeralConsumoDispositivoUseCase, VisaoGeralConsumoDispositivoUseCase>();
        }
    }
}
