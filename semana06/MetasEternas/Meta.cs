using System;

public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    // Getters protegidos ou públicos para manter o encapsulamento
    public string GetNome() => _nome;
    public string GetDescricao() => _descricao;
    public int GetPontos() => _pontos;

    // Métodos polimórficos que cada classe filha implementará à sua maneira
    public abstract int RegistrarEvento();
    public abstract bool EstaConcluida();
    public abstract string ObterRepresentacaoString();

    public virtual string ObterDetalhesLista()
    {
        string checkbox = EstaConcluida() ? "[X]" : "[ ]";
        return $"{checkbox} {_nome} ({_descricao})";
    }
}