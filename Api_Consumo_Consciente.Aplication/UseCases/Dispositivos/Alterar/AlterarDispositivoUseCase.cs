using Api_Consumo_Consciente.Contracts.Inputs.Dispositivos;
using Api_Consumo_Consciente.Domain.Dispositivos;
using Api_Consumo_Consciente.SharedKernel.Interfaces.Repositorios.Bases;

namespace Api_Consumo_Consciente.Aplication.UseCases.Dispositivos.Alterar
{
    public class ALterarDispositivoUseCase(IBaseRep<Dispositivo> repDispositivo) : IALterarDispositivoUseCase
    {
        private readonly IBaseRep<Dispositivo> _repDispositivo = repDispositivo;

        public async Task ExecutarAsync(AlterarDispositivoInput alterarDispositivoInput)
        {
            var dispositivo = _repDispositivo.Consulta.FirstOrDefault(p => p.Id == alterarDispositivoInput.Id)
                                    ?? throw new Exception("Não foi encontrado o dispositivo para alterar.");

            dispositivo.Alterar(alterarDispositivoInput.Nome, alterarDispositivoInput.Descricao, alterarDispositivoInput.UrlImagem, alterarDispositivoInput.CodigoExterno);

            Validar(dispositivo);

            await _repDispositivo.SaveChangesAsync();
        }

        public void Validar(Dispositivo dispositivo)
        {
            var equipamentoJaCadastrado = _repDispositivo.Consulta.FirstOrDefault(p => p.Id != dispositivo.Id && (p.CodigoExterno == dispositivo.CodigoExterno || p.Nome.ToLower() == dispositivo.Nome.ToLower()));

            if (equipamentoJaCadastrado == null)
                return;

            if (equipamentoJaCadastrado.CodigoExterno == dispositivo.CodigoExterno)
                throw new Exception($"O capturador de energia com código '{dispositivo.CodigoExterno}' já está cadastrado com o nome '{equipamentoJaCadastrado.CodigoExterno}'.");

            if (equipamentoJaCadastrado.Nome.ToLower() == dispositivo.Nome.ToLower())
                throw new Exception($"O dispositivo com nome '{dispositivo.Nome}' já está cadastrado.");
        }
    }
}
