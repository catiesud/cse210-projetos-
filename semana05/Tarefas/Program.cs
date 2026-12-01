using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefaSimples = new Tarefa("Samuel Silva", "Multiplicação");
        Console.WriteLine(tarefaSimples.ObterResumo());
        Console.WriteLine();

        TarefaDeMatematica tarefaMat = new TarefaDeMatematica("Roberto Rodriguez", "Frações", "7.3", "8-19");
        Console.WriteLine(tarefaMat.ObterResumo());
        Console.WriteLine(tarefaMat.ObterListaDeTarefas());
        Console.WriteLine();

        TarefaDeRedacao tarefaRed = new TarefaDeRedacao("Maria Antunes", "História da Europa", "As Causas da Segunda Guerra Mundial");
        Console.WriteLine(tarefaRed.ObterResumo());
        Console.WriteLine(tarefaRed.ObterInformacoesDaRedacao());
    }
}