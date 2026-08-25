namespace PrecinhoBOT.Business.Models;

public class OfertaProduto : Entity
{
    public Guid ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public Guid LojaId { get; set; }
    public Loja? Loja { get; set; }

    public string UrlProduto { get; set; } = string.Empty;
    public string? SkuLoja { get; set; }

    public decimal PrecoAtual { get; set; }
    public decimal? PrecoOriginal { get; set; }
    public bool DisponivelEmEstoque { get; set; } = true;
    public DateTime UltimaVerificacaoEm { get; set; }

    public ICollection<HistoricoPreco> Historico { get; set; } = new List<HistoricoPreco>();
}
