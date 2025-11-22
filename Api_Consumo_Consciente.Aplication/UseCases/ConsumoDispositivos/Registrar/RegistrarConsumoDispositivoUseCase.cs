using Api_Consumo_Consciente.Contracts.Inputs.ConsumoDispositivos;
using Api_Consumo_Consciente.Domain.ConsumoDispositivos;
using Api_Consumo_Consciente.Domain.Dispositivos;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;
using Microsoft.EntityFrameworkCore;

namespace Api_Consumo_Consciente.Aplication.UseCases.ConsumoDispositivos.Registrar
{
    public class RegistrarConsumoDispositivoUseCase(IBaseRep<ConsumoDispositivo> repConsumoDispositivo, 
                                                    IUserContext userContext,
                                                    IBaseRep<Dispositivo> repDispositivo) : IRegistrarConsumoDispositivoUseCase
    {
        private readonly IBaseRep<ConsumoDispositivo> _repConsumoDispositivo = repConsumoDispositivo;
        private readonly IUserContext _userContext = userContext;
        private readonly IBaseRep<Dispositivo> _repDispositivo = repDispositivo;
        public async Task ExecutarAsync(RegistrarConsumoDispositivoInput registrarConsumoDispositivoInput)
        {
            var dispositivo = await _repDispositivo.Consulta.FirstOrDefaultAsync(p => p.CodigoExterno == registrarConsumoDispositivoInput.CodigoDispositivoExterno);

            if (dispositivo == null)
                return;

            var registro = new ConsumoDispositivo(_userContext.UserId, registrarConsumoDispositivoInput.ConsumoKws, dispositivo);

            await _repConsumoDispositivo.DbSet.AddAsync(registro);
            await _repConsumoDispositivo.SaveChangesAsync();
        }
    }
}
