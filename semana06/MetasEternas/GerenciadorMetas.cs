using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorMetas
{
    private List<Meta> _metas;
    private int _pontuacao;

    public GerenciadorMetas()
    {
        _metas = new List<Meta>();
        _pontuacao = 0;
    }

    public void Iniciar()
    {
        string opcao = "";
        while (opcao != "6")
        {
            ExibirInfoJogador();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Criar Nova Meta");
            Console.WriteLine("  2. Listar Metas");
            Console.WriteLine("  3. Salvar Metas");
            Console.WriteLine("  4. Carregar Metas");
            Console.WriteLine("  5. Registrar Evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma opção do menu: ");
            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    CriarMeta();
                    break;
                case "2":
                    ListarDetalhesMetas();
                    break;
                case "3":
                    SalvarMetas();
                    break;
                case "4":
                    CarregarMetas();
                    break;
                case "5":
                    RegistrarEvento();
                    break;
                case "6":
                    Console.WriteLine("Até a próxima! Continue firme na sua Missão Eterna.");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }

    private void ExibirInfoJogador()
    {
        int nivel = (_pontuacao / 1000) + 1;
        if (nivel < 1) nivel = 1;

        string titulo = nivel switch
        {
            1 => "Iniciante da Jornada",
            2 => "Aprendiz Dedicado",
            3 => "Explorador da Verdade",
            4 => "Guardião dos Hábitos",
            5 => "Mestre da Missão",
            _ => "Unicórnio Ninja Eterno"
        };

        Console.WriteLine($"\n==========================================");
        Console.WriteLine($" Pontuação: {_pontuacao} pts | Nível {nivel}: {titulo}");
        Console.WriteLine($"==========================================\n");
    }

    private void CriarMeta()
    {
        Console.WriteLine("\nOs tipos de metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas (Checklist)");
        Console.WriteLine("  4. Meta Negativa (Mau Hábito - perde pontos)");
        Console.Write("Qual tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine();

        Console.Write("Qual é uma breve descrição dela? ");
        string descricao = Console.ReadLine();

        Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
        int pontos = int.Parse(Console.ReadLine());
        ifalfa=

        if (tipo == "1")
        {
            _metas.Add(new MetaSimples(nome, descricao, pontos));
        }
        else if (tipo == "2")
        {
            _metas.Add(new MetaEterna(nome, descricao, pontos));
        }
        else if (tipo == "3")
        {
            Console.Write("Quantas vezes essa meta precisa ser cumprida para ganhar um bônus? ");
            int alvo = int.Parse(Console.ReadLine());

            Console.Write("Qual é o bônus por concluí-la tantas vezes? ");
            int bonus = int.Parse(Console.ReadLine());

            _metas.Add(new MetaChecklist(nome, descricao, pontos, alvo, bonus));
        }
        else if (tipo == "4")
        {
            _metas.Add(new MetaNegativa(nome, descricao, pontos));
        }
        else
        {
            Console.WriteLine("Tipo de meta inválido.");
        }
    }

    private void ListarDetalhesMetas()
    {
        Console.WriteLine("\nAs metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesLista()}");
        }
    }

    private void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("\nNenhuma meta cadastrada ainda.");
            return;
        }

        Console.WriteLine("\nAs metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].GetNome()}");
        }

        Console.Write("Qual meta você realizou? ");
        if (int.TryParse(Console.ReadLine(), out int indice) && indice > 0 && indice <= _metas.Count)
        {
            int nivelAnterior = (_pontuacao / 1000) + 1;
            int pontosGanhos = _metas[indice - 1].RegistrarEvento();
            _pontuacao += pontosGanhos;

            if (pontosGanhos > 0)
            {
                Console.WriteLine($"Parabéns! Você ganhou {pontosGanhos} pontos!");
            }
            else if (pontosGanhos < 0)
            {
                Console.WriteLine($"Ops! Você perdeu {Math.Abs(pontosGanhos)} pontos. Amanhã é um novo dia!");
            }
            else
            {
                Console.WriteLine("Esta meta já havia sido concluída anteriormente.");
            }

            int novoNivel = (_pontuacao / 1000) + 1;
            if (novoNivel > nivelAnterior)
            {
                Console.WriteLine($"*** SUBIU DE NÍVEL! Agora você está no Nível {novoNivel}! ***");
            }
        }
        else
        {
            Console.WriteLine("Seleção inválida.");
        }
    }

    private void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para salvar as metas (ex: metas.txt)? ");
        string nomeArquivo = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(nomeArquivo))
        {
            outputFile.WriteLine(_pontuacao);
            foreach (Meta meta in _metas)
            {
                outputFile.WriteLine(meta.ObterRepresentacaoString());
            }
        }
        Console.WriteLine("Metas salvas com sucesso!");
    }

    private void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo para carregar as metas (ex: metas.txt)? ");
        string nomeArquivo = Console.ReadLine();

        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(nomeArquivo);
        _metas.Clear();
        _pontuacao = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split("|");
            string tipo = partes[0];
            string nome = partes[1];
            string descricao = partes[2];
            int pontos = int.Parse(partes[3]);

            if (tipo == "MetaSimples")
            {
                bool concluida = bool.Parse(partes[4]);
                _metas.Add(new MetaSimples(nome, descricao, pontos, concluida));
            }
            else if (tipo == "MetaEterna")
            {
                _metas.Add(new MetaEterna(nome, descricao, pontos));
            }
            else if (tipo == "MetaChecklist")
            {
                int bonus = int.Parse(partes[4]);
                int alvo = int.Parse(partes[5]);
                int atual = int.Parse(partes[6]);
                _metas.Add(new MetaChecklist(nome, descricao, pontos, alvo, bonus, atual));
            }
            else if (tipo == "MetaNegativa")
            {
                _metas.Add(new MetaNegativa(nome, descricao, pontos));
            }
        }
        Console.WriteLine("Metas carregadas com sucesso!");
    }
}