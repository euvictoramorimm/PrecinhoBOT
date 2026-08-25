namespace PrecinhoBOT.Business.Models;

public class Produto : Entity
{
    public string Nome { get; set; } = string.Empty;
    public string? Marca { get; set; }
    
    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
    public ICollection<OfertaProduto> Ofertas { get; set; } = new List<OfertaProduto>();
}
