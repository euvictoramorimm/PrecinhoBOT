using System.ComponentModel.DataAnnotations;

namespace PrecinhoBOT.Api.DTOs;

public class CriarHistoricoPrecoDto
{
    public required Guid OfertaProdutoId { get; init; }

    [Range(0, double.MaxValue)]
    public required decimal Preco { get; init; }
}
