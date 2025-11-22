using Api_Consumo_Consciente.Contracts.Inputs.Dispositivos;
using Api_Consumo_Consciente.Domain.Dispositivos;
using Api_Consumo_Consciente.SharedKernel.Contextos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Novos
{
    public class NovoDispositivoUseCase(IBaseRep<Dispositivo> repDispositivo, IUserContext userContext) : INovoDispositivoUseCase
    {
        private readonly IBaseRep<Dispositivo> _repDispositivo = repDispositivo;
        private readonly IUserContext _userContext = userContext;

        public async Task ExecutarAsync(NovoDispositivoInput novoDispositivoInput)
        {
            var novoDispositivo = new Dispositivo(novoDispositivoInput.Nome, novoDispositivoInput.Descricao, novoDispositivoInput.UrlImagem, novoDispositivoInput.CodigoExterno, _userContext.UserId);

            Validar(novoDispositivo);

            await _repDispositivo.DbSet.AddAsync(novoDispositivo);
            await _repDispositivo.SaveChangesAsync();
        }

        public void Validar(Dispositivo novoDispositivo)
        {
            var equipamentoJaCadastrado = _repDispositivo.Consulta.FirstOrDefault(p => p.CodigoExterno == novoDispositivo.CodigoExterno || p.Nome.ToLower() == novoDispositivo.Nome.ToLower());

            if (equipamentoJaCadastrado == null)
                return;

            if (equipamentoJaCadastrado.CodigoExterno == novoDispositivo.CodigoExterno)
                throw new Exception($"O capturador de energia com código '{novoDispositivo.CodigoExterno}' já está cadastrado com o nome '{equipamentoJaCadastrado.CodigoExterno}'.");

            if (equipamentoJaCadastrado.Nome.ToLower() == novoDispositivo.Nome.ToLower())
                throw new Exception($"O dispositivo com nome '{novoDispositivo.Nome}' já está cadastrado.");
        }
    }
}
