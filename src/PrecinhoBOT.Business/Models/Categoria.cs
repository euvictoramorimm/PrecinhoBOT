namespace PrecinhoBOT.Business.Models;

public class Categoria : Entity
{
    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
