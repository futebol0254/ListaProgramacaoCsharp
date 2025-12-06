Console.WriteLine("Digite um número inteiro:");
string entrada = Console.ReadLine();
int num = int.Parse(entrada);

if (num % 2 == 0)
{
    Console.WriteLine("O número " + num + " é par!");
}
else
{
    Console.WriteLine("O número " + num + " é ímpar!");
}