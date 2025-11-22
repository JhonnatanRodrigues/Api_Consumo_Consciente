using Api_Consumo_Consciente.Contracts.Bases;
using Api_Consumo_Consciente.Repository.Contexto.Interceptors;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;

namespace Api_Consumo_Consciente.Repository.Contexto
{
    public class ContextoBanco(DbContextOptions options, IUserContext servicioUser) : DbContext(options)
    {
        private readonly int IdUser = servicioUser.UserId;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoBanco).Assembly);
            modelBuilder.Ignore<Dictionary<string, object>>();

            foreach (var entidade in modelBuilder.Model.GetEntityTypes())
            {
                var tipo = entidade.ClrType;

                if (typeof(IIdentificadorUser).IsAssignableFrom(tipo))
                {
                    var metodo = typeof(ContextoBanco).GetMethod(nameof(GerarFiltroGlobalTenant), BindingFlags.NonPublic | BindingFlags.Static)?.MakeGenericMethod(tipo);

                    var filtro = metodo?.Invoke(null, new object[] { this })!;
                    entidade.SetQueryFilter((LambdaExpression)filtro);
                    entidade.AddIndex(entidade.FindProperty(nameof(IIdentificadorUser.IdUser))!);
                }
                else if (tipo.DevePularValidacaoTenant())
                {
                    continue;
                }
                else
                {
                    throw new Exception($"A entidade {entidade} não esta marcada como tenant comum.");
                }
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies() // Habilita o Lazy Loading
                          .LogTo(Console.WriteLine, LogLevel.Information)
                          .EnableSensitiveDataLogging();

            base.OnConfiguring(optionsBuilder);
        }

        private static Expression<Func<TEntidade, bool>> GerarFiltroGlobalTenant<TEntidade>(ContextoBanco contexto) where TEntidade : class, IIdentificadorUser
        {
            Expression<Func<TEntidade, bool>> filtro = x => x.IdUser == contexto.IdUser;
            return filtro;
        }
    }

    public class QueryInterceptor : DbCommandInterceptor
    {
        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            Console.WriteLine(command.CommandText); // Consulta SQL
            foreach (DbParameter param in command.Parameters)
            {
                Console.WriteLine($"{param.ParameterName}: {param.Value}{Environment.NewLine}");
            }
            return base.ReaderExecuting(command, eventData, result);
        }
    }
}
