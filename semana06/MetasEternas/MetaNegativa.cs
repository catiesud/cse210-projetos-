public class MetaNegativa : Meta
{
    public MetaNegativa(string nome, string descricao, int pontosPerdidos) 
        : base(nome, descricao, pontosPerdidos)
    {
    }

    public override int RegistrarEvento()
    {
        // Retorna um valor negativo para subtrair da pontuação total
        return -Math.Abs(GetPontos());
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterDetalhesLista()
    {
        return $"[!] {GetNome()} ({GetDescricao()}) -- Penalidade: -{GetPontos()} pts";
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaNegativa|{GetNome()}|{GetDescricao()}|{GetPontos()}";
    }
}