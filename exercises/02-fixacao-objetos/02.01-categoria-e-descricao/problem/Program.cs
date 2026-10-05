Categoria categoria = new Categoria();
categoria.Nome = "Hardware";

string resultado = categoria.Descricao();
const string esperado = "Categoria: Hardware";

Console.WriteLine($"Esperado: {esperado}");
Console.WriteLine($"Recebido: {resultado}");
Console.WriteLine();
Console.WriteLine(resultado == esperado
    ? "✅ EXERCÍCIO CONCLUÍDO"
    : "❌ Ainda não. Faça Descricao usar a propriedade Nome.");

public class Categoria
{
    public string Nome { get; set; } = string.Empty;

    public string Descricao()
    {
        // Altere somente o retorno abaixo. Não escreva "Hardware" diretamente.
        return $"Categoria: {Nome}";
    }
}
