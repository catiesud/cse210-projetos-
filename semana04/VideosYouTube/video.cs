
using System.Collections.Generic;

namespace MonitorYouTube
{
    public class Video
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int DuracaoEmSegundos { get; set; }
        public List<Comentario> Comentarios { get; set; }

        public Video(string titulo, string autor, int duracaoEmSegundos)
        {
            Titulo = titulo;
            Autor = autor;
            DuracaoEmSegundos = duracaoEmSegundos;
            Comentarios = new List<Comentario>();
        }

        public void AdicionarComentario(Comentario comentario)
        {
            Comentarios.Add(comentario);
        }

        public int ObterNumeroDeComentarios()
        {
            return Comentarios.Count;
        }

        public void ExibirDetalhes()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Duração: {DuracaoEmSegundos} segundos");
            Console.WriteLine($"Número de comentários: {ObterNumeroDeComentarios()}");
            Console.WriteLine("Comentários:");

            foreach (Comentario comentario in Comentarios)
            {
                comentario.Exibir();
            }

            Console.WriteLine(new string('-', 45));
        }
    }
}