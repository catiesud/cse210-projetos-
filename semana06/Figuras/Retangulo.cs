namespace Figuras;

public class Quadrado : Figura
{
    private double _lado;

    public Qetangulo(string cor, double lado) : base(cor)
    {
        _lado = lado;
    }

    public override double ObterArea()
    {
        return _lado * _lado;
    }
}