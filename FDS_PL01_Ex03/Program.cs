using System.Globalization;
CultureInfo.CurrentCulture =
    CultureInfo.GetCultureInfo("pt-PT");

Console.WriteLine("Inserir preço");
if (!decimal.TryParse(Console.ReadLine(), out decimal preco) || preco < 0 || preco > 500)
{
Console.WriteLine("Preço inválido.");
return;
}

Console.WriteLine("Inserir quantidade");
if (!decimal.TryParse(Console.ReadLine(), out decimal quantidade) || quantidade < 1 || quantidade > 20)
{
    Console.WriteLine("Quantidade inválida.");
    return;
}

decimal subtotal = preco * quantidade;
decimal desconto = 0;

if (subtotal >= 100)
{
    desconto = subtotal * 0.1m;
}

Console.WriteLine($"Subtotal: (subtotal:F2)");
Console.WriteLine($"Desconto: (desconto:F2)");
Console.WriteLine($"Total: (subtotal - desconto:F2)");

// Testes pedicdos no enunciado do exercicio concluidos com sucesso. Necessitei de ajuda para concluir a linha 24 para perceber como calcular o desconto
// com decimal.
