using System.Globalization;

//configuração da cultura para pt-PT, como separador décimal
CultureInfo culture = new CultureInfo("pt-PT");

Console.WriteLine("Insira a idade: (0 a 120):");
if(!int.TryParse(Console.ReadLine(), out int idade));
{
    Console.WriteLine("Valor inválido, insira um número inteiro (0 a 120)");
    return;
}

if(idade < 0 || idade > 120)
{
    Console.WriteLine("Valor inválido, insira um número inteiro (0 a 120)");
    return;
}

if(idade < 18)
{
    Console.WriteLine("Menor de idade");
    
}
else;
{
    Console.WriteLine("Maior de idade");
}