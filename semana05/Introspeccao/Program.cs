using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

/*
 * ITENS QUE VÃO ALÉM DOS REQUISITOS (CRIATIVIDADE):
 * 1. Registro em memória e persistência em arquivo ("log_atividades.txt") com
 *    contagem de execuções por atividade, data/hora e duração, acionado
 *    diretamente pela classe base sem uso de reflexão.
 * 2. Seleção sem repetição ("ciclo completo"): embaralha/controla listas de
 *    temas e perguntas para que nenhuma seja repetida antes de todas serem usadas.
 * 3. Opção no menu para consultar o histórico salvo e a frequência por atividade.
 */

namespace ProgramaIntrospeccao
{
    internal abstract class Atividade
    {
        private readonly string _nome;
        private readonly string _descricao;
        private readonly RegistroAtividades? _registro;
        private int _duracaoSegundos;

        protected Atividade(string nome, string descricao, RegistroAtividades? registro = null)
        {
            _nome = nome;
            _descricao = descricao;
            _registro = registro;
        }

        public string Nome => _nome;

        protected int DuracaoSegundos => _duracaoSegundos;

        public void ExibirMensagemInicial()
        {
            Console.Clear();
            Console.WriteLine($"=== {_nome} ===\n");
            Console.WriteLine(_descricao);
            Console.WriteLine();

            _duracaoSegundos = SolicitarDuracaoSegundos();

            Console.WriteLine("\nPrepare-se para começar...");
            MostrarSpinner(4);
        }

        public void ExibirMensagemFinal()
        {
            Console.WriteLine("\nMuito bom trabalho!");
            MostrarSpinner(3);

            Console.WriteLine($"\nVocê concluiu a atividade \"{_nome}\" com duração de {_duracaoSegundos} segundos.");
            MostrarSpinner(4);

            _registro?.RegistrarExecucao(_nome, _duracaoSegundos);
        }

        public abstract void Executar();

        protected void MostrarSpinner(int segundos)
        {
            string[] frames = { "|", "/", "-", "\\" };
            DateTime fim = DateTime.Now.AddSeconds(segundos);
            int i = 0;

            while (DateTime.Now < fim)
            {
                Console.Write($"\rAguarde {frames[i % frames.Length]} ");
                i++;
                Thread.Sleep(200);
            }

            Console.WriteLine("\rPronto!      ");
        }

        protected void MostrarContagemRegressiva(int segundos)
        {
            for (int i = segundos; i >= 1; i--)
            {
                Console.Write($"\rTempo restante: {i:D2}s... ");
                Thread.Sleep(1000);
            }

            Console.WriteLine("\rTempo concluído!       ");
        }

        protected bool TempoEsgotado(DateTime inicio)
        {
            return (DateTime.Now - inicio).TotalSeconds >= _duracaoSegundos;
        }

        protected int SegundosRestantes(DateTime inicio)
        {
            double restante = _duracaoSegundos - (DateTime.Now - inicio).TotalSeconds;
            return Math.Max(0, (int)Math.Ceiling(restante));
        }

        private static int SolicitarDuracaoSegundos()
        {
            while (true)
            {
                Console.Write("Por quantos segundos você deseja realizar esta atividade? ");
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int segundos) && segundos >= 5)
                {
                    return segundos;
                }

                Console.WriteLine("Digite um número inteiro válido de segundos (mínimo de 5 segundos).");
            }
        }
    }

    internal sealed class AtividadeRespiracao : Atividade
    {
        private readonly int _segundosInspirar;
        private readonly int _segundosExpirar;

        public AtividadeRespiracao(RegistroAtividades? registro = null, int segundosInspirar = 4, int segundosExpirar = 4)
            : base(
                "Atividade de Respiração",
                "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.",
                registro)
        {
            _segundosInspirar = segundosInspirar;
            _segundosExpirar = segundosExpirar;
        }

        public override void Executar()
        {
            ExibirMensagemInicial();

            DateTime inicio = DateTime.Now;
            bool inspirar = true;

            while (!TempoEsgotado(inicio))
            {
                string fase = inspirar ? "Inspire..." : "Expire...";
                int duracaoFase = Math.Min(inspirar ? _segundosInspirar : _segundosExpirar, SegundosRestantes(inicio));

                if (duracaoFase <= 0)
                {
                    break;
                }

                Console.WriteLine($"\n{fase}");
                MostrarContagemRegressiva(duracaoFase);

                inspirar = !inspirar;
            }

            ExibirMensagemFinal();
        }
    }

    internal sealed class AtividadeReflexao : Atividade
    {
        private readonly Random _random = new Random();
        private readonly List<string> _mensagensIniciais;
        private readonly List<string> _perguntas;
        private readonly List<string> _mensagensDisponiveis = new List<string>();
        private readonly List<string> _perguntasDisponiveis = new List<string>();

        public AtividadeReflexao(RegistroAtividades? registro = null)
            : base(
                "Atividade de Reflexão",
                "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida.",
                registro)
        {
            _mensagensIniciais = new List<string>
            {
                "Pense em uma ocasião em que você defendeu outra pessoa.",
                "Pense em uma ocasião em que você fez algo realmente difícil.",
                "Pense em uma ocasião em que você ajudou alguém necessitado.",
                "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
            };

            _perguntas = new List<string>
            {
                "Por que essa experiência foi significativa para você?",
                "Você já fez algo assim antes?",
                "Como você começou?",
                "Como você se sentiu quando terminou?",
                "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
                "Qual é a sua coisa favorita sobre essa experiência?",
                "O que você pode aprender com essa experiência que se aplica a outras situações?",
                "O que você aprendeu sobre si mesmo por meio dessa experiência?",
                "Como você pode manter essa experiência em mente no futuro?"
            };
        }

        public override void Executar()
        {
            ExibirMensagemInicial();

            string tema = ObterSemRepetir(_mensagensIniciais, _mensagensDisponiveis);
            Console.WriteLine($"\n--- {tema} ---");
            MostrarSpinner(4);

            DateTime inicio = DateTime.Now;

            while (!TempoEsgotado(inicio))
            {
                string pergunta = ObterSemRepetir(_perguntas, _perguntasDisponiveis);
                Console.WriteLine($"\n> {pergunta}");

                int pausa = Math.Min(6, SegundosRestantes(inicio));
                if (pausa > 0)
                {
                    MostrarSpinner(pausa);
                }
            }

            ExibirMensagemFinal();
        }

        private string ObterSemRepetir(List<string> origem, List<string> filaAtual)
        {
            if (filaAtual.Count == 0)
            {
                filaAtual.AddRange(origem);
            }

            int indice = _random.Next(filaAtual.Count);
            string escolhido = filaAtual[indice];
            filaAtual.RemoveAt(indice);
            return escolhido;
        }
    }

    internal sealed class AtividadeListagem : Atividade
    {
        private readonly Random _random = new Random();
        private readonly List<string> _prompts;
        private readonly List<string> _promptsDisponiveis = new List<string>();

        public AtividadeListagem(RegistroAtividades? registro = null)
            : base(
                "Atividade de Listagem",
                "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área.",
                registro)
        {
            _prompts = new List<string>
            {
                "Quem são as pessoas que você aprecia?",
                "Quais são seus pontos fortes pessoais?",
                "Quem são as pessoas que você ajudou esta semana?",
                "Quando você sentiu o Espírito Santo neste mês?",
                "Quem são alguns dos seus heróis pessoais?"
            };
        }

        public override void Executar()
        {
            ExibirMensagemInicial();

            string tema = ObterPromptSemRepetir();
            Console.WriteLine($"\n--- {tema} ---");
            Console.WriteLine("Comece a pensar no tema:");
            MostrarContagemRegressiva(5);

            Console.WriteLine("\nDigite um item por linha e pressione Enter. Continue até o tempo acabar:\n");

            DateTime inicio = DateTime.Now;
            int quantidadeItens = 0;

            while (!TempoEsgotado(inicio))
            {
                Console.Write($"Item {quantidadeItens + 1} ({SegundosRestantes(inicio)}s restantes): ");

                string? item = LerLinhaAteFimDoTempo(inicio);
                if (item != null && !string.IsNullOrWhiteSpace(item))
                {
                    quantidadeItens++;
                }
            }

            Console.WriteLine($"\nVocê listou {quantidadeItens} {(quantidadeItens == 1 ? "item" : "itens")}!");
            ExibirMensagemFinal();
        }

        private string ObterPromptSemRepetir()
        {
            if (_promptsDisponiveis.Count == 0)
            {
                _promptsDisponiveis.AddRange(_prompts);
            }

            int indice = _random.Next(_promptsDisponiveis.Count);
            string escolhido = _promptsDisponiveis[indice];
            _promptsDisponiveis.RemoveAt(indice);
            return escolhido;
        }

        private string? LerLinhaAteFimDoTempo(DateTime inicio)
        {
            List<char> buffer = new List<char>();

            while (!TempoEsgotado(inicio))
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo tecla = Console.ReadKey(intercept: true);

                    if (tecla.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return new string(buffer.ToArray());
                    }

                    if (tecla.Key == ConsoleKey.Backspace && buffer.Count > 0)
                    {
                        buffer.RemoveAt(buffer.Count - 1);
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(tecla.KeyChar))
                    {
                        buffer.Add(tecla.KeyChar);
                        Console.Write(tecla.KeyChar);
                    }
                }
                else
                {
                    Thread.Sleep(50);
                }
            }

            Console.WriteLine();
            return null;
        }
    }

    internal sealed class RegistroAtividades
    {
        private readonly string _caminhoArquivo;
        private readonly Dictionary<string, int> _contagemPorAtividade = new Dictionary<string, int>();

        public RegistroAtividades(string caminhoArquivo = "log_atividades.txt")
        {
            _caminhoArquivo = caminhoArquivo;
            Carregar();
        }

        public void RegistrarExecucao(string nomeAtividade, int duracaoSegundos)
        {
            if (!_contagemPorAtividade.ContainsKey(nomeAtividade))
            {
                _contagemPorAtividade[nomeAtividade] = 0;
            }

            _contagemPorAtividade[nomeAtividade]++;

            string linha = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {nomeAtividade} | {duracaoSegundos}s";
            File.AppendAllText(_caminhoArquivo, linha + Environment.NewLine);
        }

        public void ExibirResumo()
        {
            Console.Clear();
            Console.WriteLine("=== Histórico e Contagem de Atividades ===\n");

            if (_contagemPorAtividade.Count == 0)
            {
                Console.WriteLine("Nenhuma atividade registrada até o momento.");
            }
            else
            {
                foreach (KeyValuePair<string, int> par in _contagemPorAtividade)
                {
                    Console.WriteLine($"- {par.Key}: {par.Value} execução(ões)");
                }
            }

            Console.WriteLine("\n--- Registros Salvos ---");
            if (File.Exists(_caminhoArquivo))
            {
                string conteudo = File.ReadAllText(_caminhoArquivo);
                Console.WriteLine(string.IsNullOrWhiteSpace(conteudo) ? "(Arquivo vazio)" : conteudo);
            }
            else
            {
                Console.WriteLine("(Arquivo de log ainda não criado)");
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
            Console.ReadKey(true);
        }

        private void Carregar()
        {
            if (!File.Exists(_caminhoArquivo))
            {
                return;
            }

            foreach (string linha in File.ReadAllLines(_caminhoArquivo))
            {
                string[] partes = linha.Split('|');
                if (partes.Length >= 2)
                {
                    string nome = partes[1].Trim();
                    if (!string.IsNullOrEmpty(nome))
                    {
                        if (!_contagemPorAtividade.ContainsKey(nome))
                        {
                            _contagemPorAtividade[nome] = 0;
                        }
                        _contagemPorAtividade[nome]++;
                    }
                }
            }
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            RegistroAtividades registro = new RegistroAtividades();

            Atividade respiracao = new AtividadeRespiracao(registro);
            Atividade reflexao = new AtividadeReflexao(registro);
            Atividade listagem = new AtividadeListagem(registro);

            bool executando = true;

            while (executando)
            {
                Console.Clear();
                Console.WriteLine("Menu de Opções:");
                Console.WriteLine("  1. Iniciar atividade de respiração");
                Console.WriteLine("  2. Iniciar atividade de reflexão");
                Console.WriteLine("  3. Iniciar atividade de listagem");
                Console.WriteLine("  4. Ver histórico de atividades");
                Console.WriteLine("  5. Sair");
                Console.Write("\nEscolha uma opção do menu: ");

                string? opcao = Console.ReadLine()?.Trim();

                switch (opcao)
                {
                    case "1":
                        respiracao.Executar();
                        break;

                    case "2":
                        reflexao.Executar();
                        break;

                    case "3":
                        listagem.Executar();
                        break;

                    case "4":
                        registro.ExibirResumo();
                        break;

                    case "5":
                        executando = false;
                        Console.WriteLine("\nAté a próxima!");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Pressione qualquer tecla para tentar novamente...");
                        Console.ReadKey(true);
                        break;
                }
            }
        }
    }
}