
using System;

class Rectangulo
{
    double largura, altura;

    // Construtor
    public Rectangulo(double largura, double altura)
    {
        this.largura = largura;
        this.altura = altura;
    }

    // Método para calcular a área
    public double Area()
    {
        return largura * altura;
    }

    // Método para calcular o perímetro
    public double Perimetro()
    {
        return 2 * (largura + altura);
    }
}

class Program
{
    static void Main()
    {
        Rectangulo r1 = new Rectangulo(5, 3);
        Rectangulo r2 = new Rectangulo(8, 4);
        Rectangulo r3 = new Rectangulo(6, 5);

        Console.WriteLine("Área 1: " + r1.Area());
        Console.WriteLine("Área 2: " + r2.Area());
        Console.WriteLine("Área 3: " + r3.Area());

        if (r1.Area() > r2.Area() && r1.Area() > r3.Area())
            Console.WriteLine("O rectângulo 1 tem maior área.");
        else if (r2.Area() > r3.Area())
            Console.WriteLine("O rectângulo 2 tem maior área.");
        else
            Console.WriteLine("O rectângulo 3 tem maior área.");
    }
}
