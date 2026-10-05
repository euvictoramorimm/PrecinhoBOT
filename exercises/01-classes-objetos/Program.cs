Produto produto = new Produto();
produto.Nome = "SSD 1TB";
produto.Preco = 399.90m;

string resultado = produto.Resumo();
const string esperado = "Produto: SSD 1TB";

Console.WriteLine($"Esperado: {esperado}");
Console.WriteLine($"Recebido: {resultado}");
Console.WriteLine();
Console.WriteLine(resultado == esperado
    ? "✅ EXERCÍCIO CONCLUÍDO"
    : "❌ Ainda não. Altere somente o método Resumo e tente novamente.");

public class Produto
{
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }

    public string Resumo()
    {
        // Seu desafio: use a propriedade Nome para produzir "Produto: SSD 1TB".
        return $"Produto: {Nome}";
    }
}
