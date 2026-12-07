public class MetaChecklist : Meta
{
    private int _quantidadeAtual;
    private int _alvo;
    private int _bonus;

    public MetaChecklist(string nome, string descricao, int pontos, int alvo, int bonus, int quantidadeAtual = 0) 
        : base(nome, descricao, pontos)
    {
        _alvo = alvo;
        _bonus = bonus;
        _quantidadeAtual = quantidadeAtual;
    }

    public override int RegistrarEvento()
    {
        if (!EstaConcluida())
        {
            _quantidadeAtual++;
            if (_quantidadeAtual == _alvo)
            {
                return GetPontos() + _bonus;
            }
            return GetPontos();
        }
        return 0;
    }

    public override bool EstaConcluida()
    {
        return _quantidadeAtual >= _alvo;
    }

    public override string ObterDetalhesLista()
    {
        string checkbox = EstaConcluida() ? "[X]" : "[ ]";
        return $"{checkbox} {GetNome()} ({GetDescricao()}) -- Concluída {_quantidadeAtual}/{_alvo} vezes";
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaChecklist|{GetNome()}|{GetDescricao()}|{GetPontos()}|{_bonus}|{_alvo}|{_quantidadeAtual}";
    }
}