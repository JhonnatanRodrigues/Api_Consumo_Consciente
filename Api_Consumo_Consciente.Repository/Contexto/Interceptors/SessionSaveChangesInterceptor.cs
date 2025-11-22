using Api_Consumo_Consciente.Contracts.Bases;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Api_Consumo_Consciente.Repository.Contexto.Interceptors;

public class SessionSaveChangesInterceptor(IUserContext userContext) : SaveChangesInterceptor
{
    private readonly IUserContext _userContext = userContext;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        var changeTracker = eventData.Context?.ChangeTracker;

        foreach (var entityEntry in changeTracker.Entries<IIdentificadorUser>())
        {
            Console.WriteLine($"Entidade: {entityEntry.Entity.GetType().Name}, State: {entityEntry.State}");
        }

        var addedList = changeTracker?.Entries<IIdentificadorUser>().Where(p => p.State == Microsoft.EntityFrameworkCore.EntityState.Added).ToList() ?? [];
        foreach (var entityEntry in addedList)
        {
            entityEntry.Property(x => x.IdUser).CurrentValue = _userContext.UserId;
        }
        var modifiedList = changeTracker?.Entries<IIdentificadorUser>().Where(p => p.State == Microsoft.EntityFrameworkCore.EntityState.Modified).ToList() ?? [];
        foreach (var entityEntry in modifiedList)
        {
            entityEntry.Property(x => x.IdUser).CurrentValue = _userContext.UserId;
        }

        return base.SavingChanges(eventData, result);
    }
}

