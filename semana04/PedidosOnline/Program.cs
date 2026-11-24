
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SistemaPedidos
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo culturaEua = CultureInfo.InvariantCulture;

            // Pedido 1: Cliente nos EUA (frete de $ 5)
            Endereco enderecoEua = new Endereco("742 Evergreen Terrace", "Springfield", "IL", "EUA");
            Cliente clienteEua = new Cliente("Marlene Guillaume", enderecoEua);

            List<Produto> produtosPedido1 = new List<Produto>
            {
                new Produto("Teclado Mecânico Compacto", "PRD-101", 85.00, 1),
                new Produto("Mouse Sem Fio Ergonômico", "PRD-204", 40.00, 2),
                new Produto("Cabo USB-C Trançado 2m", "PRD-309", 15.00, 2)
            };

            Pedido pedido1 = new Pedido(clienteEua, produtosPedido1);

            // Pedido 2: Cliente fora dos EUA (frete de $ 35)
            Endereco enderecoInternacional = new Endereco("Av. Paulista, 1578", "São Paulo", "SP", "Brasil");
            Cliente clienteInternacional = new Cliente("Catiana Guillaume", enderecoInternacional);

            List<Produto> produtosPedido2 = new List<Produto>
            {
                new Produto("Webcam Full HD", "PRD-410", 60.00, 1),
                new Produto("Suporte Articulado para Monitor", "PRD-512", 45.00, 2),
                new Produto("Hub USB 7 Portas", "PRD-618", 25.00, 1)
            };

            Pedido pedido2 = new Pedido(clienteInternacional, produtosPedido2);

            List<Pedido> pedidos = new List<Pedido> { pedido1, pedido2 };

            for (int i = 0; i < pedidos.Count; i++)
            {
                Pedido pedidoAtual = pedidos[i];
                Console.WriteLine($"*** PEDIDO #{i + 1} ***");
                Console.WriteLine(pedidoAtual.ObterEtiquetaEmbalagem());
                Console.WriteLine();
                Console.WriteLine(pedidoAtual.ObterEtiquetaEnvio());
                Console.WriteLine();
                Console.WriteLine($"Custo de Envio: ${pedidoAtual.ObterCustoEnvio().ToString("F2", culturaEua)}");
                Console.WriteLine($"Preço Total do Pedido: ${pedidoAtual.CalcularCustoTotal().ToString("F2", culturaEua)}");
                Console.WriteLine(new string('=', 45));
                Console.WriteLine();
            }
        }
    }
}