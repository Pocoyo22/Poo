var r = new Rectangulo(3, 4);
Console.WriteLine(r.Area());       // 12
Console.WriteLine(r.Perimetro());  // 14

class Rectangulo (double Base, double Altura)
{
    public double Area () => Base * Altura;
    public double Perimetro () => 2 * (Base + Altura);
    }