using Microsoft.EntityFrameworkCore;

namespace Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases
{
    public interface IBaseRep<TEnt> 
        where TEnt : class
    {
        DbSet<TEnt> DbSet { get; }
        IQueryable<TEnt> Consulta { get; }
        Task SaveChangesAsync();
    }
}
