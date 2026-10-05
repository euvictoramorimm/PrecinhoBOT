Produto primeiro = new Produto();
Produto segundo = new Produto();

primeiro.Nome = "Teclado";
segundo.Nome = "Mouse";

string resumoPrimeiro = primeiro.Resumo();
string resumoSegundo = segundo.Resumo();

const string esperadoPrimeiro = "Produto: Teclado";
const string esperadoSegundo = "Produto: Mouse";

bool primeiroCorreto = resumoPrimeiro == esperadoPrimeiro;
bool segundoCorreto = resumoSegundo == esperadoSegundo;

Console.WriteLine($"Primeiro: {resumoPrimeiro}");
Console.WriteLine($"Segundo:  {resumoSegundo}");
Console.WriteLine();
Console.WriteLine(primeiroCorreto ? "✅ Primeiro objeto correto" : "❌ Primeiro objeto incorreto");
Console.WriteLine(segundoCorreto ? "✅ Segundo objeto correto" : "❌ Segundo objeto incorreto");
Console.WriteLine();
Console.WriteLine(primeiroCorreto && segundoCorreto
    ? "✅ EXERCÍCIO CONCLUÍDO"
    : "Ainda faltam atribuições. Revise os dois comentários TODO.");

public class Produto
{
    public string Nome { get; set; } = string.Empty;

    public string Resumo()
    {
        return $"Produto: {Nome}";
    }
}
