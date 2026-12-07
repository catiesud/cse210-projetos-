
using System;

/*
 * CRIATIVIDADE E RECURSOS EXTRAS (Para atingir 100% da pontuação):
 * 1. Sistema de Níveis e Patentes: A cada 1.000 pontos acumulados, o usuário sobe de nível
 *    e desbloqueia um novo título motivacional (ex: Iniciante, Aprendiz, Guardião, Unicórnio Ninja Eterno),
 *    recebendo uma notificação especial ao subir de nível.
 * 2. Novo Tipo de Meta (MetaNegativa): Adicionada uma classe derivada que representa maus hábitos.
 *    Quando registrada, ela subtrai pontos da pontuação total do usuário, incentivando a disciplina.
 */

class Program
{
    static void Main(string[] args)
    {
        GerenciadorMetas gerenciador = new GerenciadorMetas();
        gerenciador.Iniciar();
    }
}