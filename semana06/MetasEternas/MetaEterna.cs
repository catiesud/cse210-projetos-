public class MetaEterna : Meta
{
    public MetaEterna(string nome, string descricao, int pontos) 
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        // Nunca é concluída, sempre retorna os pontos ao ser registrada
        return GetPontos();
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaEterna|{GetNome()}|{GetDescricao()}|{GetPontos()}";
    }
}