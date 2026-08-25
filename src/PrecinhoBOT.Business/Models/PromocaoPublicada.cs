namespace PrecinhoBOT.Business.Models;

public class PromocaoPublicada : Entity
{
    public Guid OfertaProdutoId { get; set; }
    public OfertaProduto? OfertaProduto { get; set; }

    public Guid CanalNotificacaoId { get; set; }
    public CanalNotificacao? CanalNotificacao { get; set; }

    public decimal PrecoNaPublicacao { get; set; }
    public DateTime PublicadoEm { get; set; }
}
