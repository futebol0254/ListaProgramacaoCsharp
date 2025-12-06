Console.WriteLine("Insira a temperatura para ser convertida (ºC):");
string entrada = Console.ReadLine();
double C = double.Parse(entrada);
double F = 0;

F = (C * 1.8 + 32);
Console.WriteLine("A temperatura de " + C + "ºC convertida para Fahrenheit é : " + F + "ºF");