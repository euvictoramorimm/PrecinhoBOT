using System.ComponentModel.DataAnnotations;

namespace PrecinhoBOT.Api.DTOs;

public class AtualizarHistoricoPrecoDto
{
    [Range(0, double.MaxValue)]
    public required decimal Preco { get; init; }
}
