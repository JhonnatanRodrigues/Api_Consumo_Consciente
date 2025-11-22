using Api_Consumo_Consciente.Contracts.Bases;
using Api_Consumo_Consciente.Domain.Dispositivos;
using Api_Consumo_Consciente.SharedKernel.Auxiliares;

namespace Api_Consumo_Consciente.Domain.ConsumoDispositivos
{
    public class ConsumoDispositivo: IIdentificadorUser
    {
        public ConsumoDispositivo() { }

        public ConsumoDispositivo(int idUser, decimal consumoKws, Dispositivo dispositivo)
        {
            IdUser = idUser;
            ConsumoKws = consumoKws;
            CodigoDispositivo = dispositivo.Id;
            Dispositivo = dispositivo;
            DataHoraRegistrado = new DateTime().AplicarDataHoraAtual();
        }

        public int Id { get; set; }
        public int IdUser { get; set; }
        public int CodigoDispositivo { get; private set; }
        public decimal ConsumoKws { get; private set; }
        public DateTime DataHoraRegistrado { get; private set; }

        public virtual Dispositivo Dispositivo { get; set; }
    }
}
