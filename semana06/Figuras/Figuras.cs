namespace Figuras;

public class Figura
{
    private string _cor;

    public string Cor
    {
        get => _cor;
        set => _cor = value;
    }

    public Figura(string cor)
    {
        _cor = cor;
    }

    public string ObterCor()
    {
        return _cor;
    }

    public void DefinirCor(string cor)
    {
        _cor = cor;
    }

    public virtual double ObterArea()
    {
        return 0;
    }
}