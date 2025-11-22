using Api_Consumo_Consciente.Repository.Contexto;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;
using Microsoft.EntityFrameworkCore;

namespace Api_Consumo_Consciente.Repository.Repositorios.Bases
{
    public class BaseRep<TEnt>(ContextoBanco contexto) : IBaseRep<TEnt>
        where TEnt : class
    {
        private readonly ContextoBanco _Db = contexto;
        private readonly DbSet<TEnt> _DbSet = contexto.Set<TEnt>();

        public IQueryable<TEnt> Consulta => _DbSet;
        public DbSet<TEnt> DbSet => _DbSet;

        public async Task SaveChangesAsync()
        {
            await _Db.SaveChangesAsync();
        }
    }
}
