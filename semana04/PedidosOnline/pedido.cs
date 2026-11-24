
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SistemaPedidos
{
    public class Pedido
    {
        private List<Produto> _produtos;
        private Cliente _cliente;

        public Pedido(Cliente cliente)
        {
            _cliente = cliente;
            _produtos = new List<Produto>();
        }

        public Pedido(Cliente cliente, List<Produto> produtos)
        {
            _cliente = cliente;
            _produtos = produtos ?? new List<Produto>();
        }

        public List<Produto> Produtos
        {
            get { return _produtos; }
            set { _produtos = value; }
        }

        public Cliente Cliente
        {
            get { return _cliente; }
            set { _cliente = value; }
        }

        public void AdicionarProduto(Produto produto)
        {
            _produtos.Add(produto);
        }

        public double ObterCustoEnvio()
        {
            return _cliente != null && _cliente.MoraNosEua() ? 5.0 : 35.0;
        }

        public double CalcularCustoTotal()
        {
            double subtotalProdutos = 0.0;

            foreach (Produto produto in _produtos)
            {
                subtotalProdutos += produto.ObterCustoTotal();
            }

            return subtotalProdutos + ObterCustoEnvio();
        }

        public string ObterEtiquetaEmbalagem()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ETIQUETA DE EMBALAGEM ===");

            foreach (Produto produto in _produtos)
            {
                sb.AppendLine($"Produto: {produto.Nome} | ID: {produto.IdProduto} (Qtd: {produto.Quantidade})");
            }

            return sb.ToString().TrimEnd();
        }

        public string ObterEtiquetaEnvio()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ETIQUETA DE ENVIO ===");
            sb.AppendLine($"Cliente: {_cliente.Nome}");
            sb.AppendLine(_cliente.Endereco.ObterEnderecoCompleto());

            return sb.ToString().TrimEnd();
        }
    }
}