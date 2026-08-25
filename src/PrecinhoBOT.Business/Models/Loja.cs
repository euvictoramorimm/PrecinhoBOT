namespace PrecinhoBOT.Business.Models;

public class Loja : Entity
{
    public string Nome { get; set; } = string.Empty;
    public string UrlBase { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;

    public ICollection<OfertaProduto> Ofertas { get; set; } = new List<OfertaProduto>();
}
