using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public class HistoricoPrecoRepository(IOfertaProdutoRepository ofertaRepository) : IHistoricoPrecoRepository
{
    public async Task<IEnumerable<HistoricoPreco>> ObterTodosAsync()
    {
        var ofertas = await ofertaRepository.ObterTodosAsync();
        return ofertas.SelectMany(oferta => oferta.Historico).ToArray();
    }

    public async Task<HistoricoPreco?> ObterPorIdAsync(Guid id)
        => (await ObterTodosAsync()).FirstOrDefault(registro => registro.Id == id);

    public void Adicionar(OfertaProduto oferta, HistoricoPreco registro)
    {
        lock (oferta)
        {
            oferta.Historico = [..oferta.Historico, registro];
        }
    }

    public async Task<bool> AtualizarAsync(HistoricoPreco registro, decimal preco)
    {
        var oferta = await ofertaRepository.ObterPorIdAsync(registro.OfertaProdutoId);
        if (oferta is null)
            return false;

        lock (oferta)
        {
            var historico = oferta.Historico.ToList();
            var indice = historico.FindIndex(item => item.Id == registro.Id);
            if (indice < 0)
                return false;

            var existente = historico[indice];
            historico[indice] = new HistoricoPreco
            {
                Id = existente.Id,
                CriadoEm = existente.CriadoEm,
                OfertaProdutoId = existente.OfertaProdutoId,
                CapturadoEm = existente.CapturadoEm,
                Preco = preco,
            };
            oferta.Historico = historico;
            return true;
        }
    }

    public async Task<bool> RemoverAsync(HistoricoPreco registro)
    {
        var oferta = await ofertaRepository.ObterPorIdAsync(registro.OfertaProdutoId);
        if (oferta is null)
            return false;

        lock (oferta)
        {
            var historico = oferta.Historico.ToList();
            if (historico.RemoveAll(item => item.Id == registro.Id) == 0)
                return false;

            oferta.Historico = historico;
            return true;
        }
    }
}
