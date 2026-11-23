using System.ComponentModel.DataAnnotations;

namespace PrecinhoBOT.Api.DTOs;

public class SalvarPromocaoPublicadaDto
{
    public required Guid OfertaProdutoId { get; init; }
    public required Guid CanalNotificacaoId { get; init; }

    [Range(0, double.MaxValue)]
    public required decimal PrecoNaPublicacao { get; init; }
}
