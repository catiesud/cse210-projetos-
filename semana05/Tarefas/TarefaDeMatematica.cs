using System;

public class TarefaDeMatematica : Tarefa
{
    private string _capituloLivroDidatico;
    private string _problemas;

    public TarefaDeMatematica(string nomeEstudante, string topico, string capituloLivroDidatico, string problemas)
        : base(nomeEstudante, topico)
    {
        _capituloLivroDidatico = capituloLivroDidatico;
        _problemas = problemas;
    }

    public string ObterListaDeTarefas()
    {
        return $"Capítulo {_capituloLivroDidatico} Problemas {_problemas}";
    }
}