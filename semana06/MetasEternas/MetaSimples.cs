public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, int pontos, bool concluida = false) 
        : base(nome, descricao, pontos)
    {
        _estaConcluida = concluida;
    }

    public override int RegistrarEvento()
    {
        if (!_estaConcluida)
        {
            _estaConcluida = true;
            return GetPontos();
        }
        return 0; // Já foi concluída antes, não dá pontos novamente
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaSimples|{GetNome()}|{GetDescricao()}|{GetPontos()}|{_estaConcluida}";
    }
}