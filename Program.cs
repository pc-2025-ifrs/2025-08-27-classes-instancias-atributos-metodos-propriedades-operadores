// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Substantivo => Tipo (Classe, Enumerado, Struct, Record)
// Dinheiro
double valor = 0.10;

// instanciação (criar uma instância -> objeto)
Dinheiro d1 = new Dinheiro(2, 50); // 250 -> 2.5
var d2 = new Dinheiro(1, 99);
Dinheiro d3 = new(2, 50);

Console.WriteLine(d1.Valor);
// ToString é o método padrão
Console.WriteLine(d1); // R$ 2.50

// == por padrão, verifica se é a mesma instância
Console.WriteLine(d1.Equals(d3)); // True
Console.WriteLine(d1 == d3); // True
// == != + - / * %  ** => operadores

Dinheiro soma = d1.Somar(d3);
Console.WriteLine(soma);

Dinheiro soma2 = d1 + d3;
Console.WriteLine(soma2);
// Dinheiro + int  2,50 + 10
Dinheiro soma3 = d1 + 10; // centavos



