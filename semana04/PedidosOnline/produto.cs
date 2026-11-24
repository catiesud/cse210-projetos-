
namespace SistemaPedidos
{
    public class Produto
    {
        private string _nome;
        private string _idProduto;
        private double _precoUnitario;
        private int _quantidade;

        public Produto(string nome, string idProduto, double precoUnitario, int quantidade)
        {
            _nome = nome;
            _idProduto = idProduto;
            _precoUnitario = precoUnitario;
            _quantidade = quantidade;
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public string IdProduto
        {
            get { return _idProduto; }
            set { _idProduto = value; }
        }

        public double PrecoUnitario
        {
            get { return _precoUnitario; }
            set { _precoUnitario = value; }
        }

        public int Quantidade
        {
            get { return _quantidade; }
            set { _quantidade = value; }
        }

        public double ObterCustoTotal()
        {
            return _precoUnitario * _quantidade;
        }
    }
}