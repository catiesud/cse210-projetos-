using Figuras;

Quadrado quadradoTeste = new Quadrado("Vermelho", 4);
Console.WriteLine($"Teste Quadrado -> Cor: {quadradoTeste.ObterCor()}, Área: {quadradoTeste.ObterArea():F2}");

Retangulo retanguloTeste = new Retangulo("Azul", 5, 3);
Console.WriteLine($"Teste Retângulo -> Cor: {retanguloTeste.ObterCor()}, Área: {retanguloTeste.ObterArea():F2}");

Circulo circuloTeste = new Circulo("Verde", 2.5);
Console.WriteLine($"Teste Círculo -> Cor: {circuloTeste.ObterCor()}, Área: {circuloTeste.ObterArea():F2}");

Console.WriteLine("\n--- Lista de Figuras ---");

List<Figura> figuras = new List<Figura>
{
    new Quadrado("Amarelo", 6),
    new Retangulo("Roxo", 8, 2),
    new Circulo("Laranja", 3)
};

foreach (Figura figura in figuras)
{
    Console.WriteLine($"Cor: {figura.ObterCor()} | Área: {figura.ObterArea():F2}");
}