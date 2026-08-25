namespace PrecinhoBOT.Business.Models;

public class HistoricoPreco : Entity
{
    public Guid OfertaProdutoId { get; set; }
    public OfertaProduto? OfertaProduto { get; set; }

    public decimal Preco { get; set; }
    public DateTime CapturadoEm { get; set; }
}
