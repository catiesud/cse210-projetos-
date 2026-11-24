using System;
using System.Collections.Generic;

namespace MonitorYouTube
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Video> videos = new List<Video>();

            // Vídeo 1
            Video video1 = new Video("Fundamentos de C# e Programação Orientada a Objetos", "Dev na Prática", 1420);
            video1.AdicionarComentario(new Comentario("Lucas Almeida", "Explicação muito clara sobre classes e objetos!"));
            video1.AdicionarComentario(new Comentario("Mariana Costa", "Ajudou bastante no meu trabalho da faculdade."));
            video1.AdicionarComentario(new Comentario("Rafael Souza", "Excelente didática, aguardo a parte 2."));
            videos.Add(video1);

            // Vídeo 2
            Video video2 = new Video("Como Funcionam as Estruturas de Dados em 15 Minutos", "Código Limpo BR", 915);
            video2.AdicionarComentario(new Comentario("Bispo Oliveira", "Listas e dicionários ficaram bem fáceis de entender."));
            video2.AdicionarComentario(new Comentario("Elder Rocha", "Ótimo resumo para revisar antes da prova."));
            video2.AdicionarComentario(new Comentario("Camila Pereira", "Gostei dos exemplos práticos durante o vídeo."));
            videos.Add(video2);

            // Vídeo 3
            Video video3 = new Video("Boas Práticas de Organização de Código no .NET", "Arquitetura & Código", 1890);
            video3.AdicionarComentario(new Comentario("Pedro Henrique", "Separar responsabilidades deixa tudo muito mais legível."));
            video3.AdicionarComentario(new Comentario("Nefi Alcantara", "Vou aplicar essa estrutura no meu projeto atual."));
            video3.AdicionarComentario(new Comentario("Moroni Martins", "Conteúdo direto ao ponto e sem enrolação."));
            videos.Add(video3);

            // Exibe todos os vídeos e respectivos comentários
            foreach (Video video in videos)
            {
                video.ExibirDetalhes();
            }
        }
    }
}