
using System.Text;

namespace SistemaPedidos
{
    public class Endereco
    {
        private string _rua;
        private string _cidade;
        private string _estado;
        private string _pais;

        public Endereco(string rua, string cidade, string estado, string pais)
        {
            _rua = rua;
            _cidade = cidade;
            _estado = estado;
            _pais = pais;
        }

        public string Rua
        {
            get { return _rua; }
            set { _rua = value; }
        }

        public string Cidade
        {
            get { return _cidade; }
            set { _cidade = value; }
        }

        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public string Pais
        {
            get { return _pais; }
            set { _pais = value; }
        }

        public bool EhNosEua()
        {
            if (string.IsNullOrWhiteSpace(_pais))
            {
                return false;
            }

            string paisNormalizado = _pais.Trim().ToUpperInvariant();
            return paisNormalizado == "EUA" ||
                   paisNormalizado == "USA" ||
                   paisNormalizado == "US" ||
                   paisNormalizado == "ESTADOS UNIDOS" ||
                   paisNormalizado == "UNITED STATES" ||
                   paisNormalizado == "UNITED STATES OF AMERICA";
        }

        public string ObterEnderecoCompleto()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(_rua);
            sb.Append($"{_cidade}, {_estado}");
            sb.AppendLine();
            sb.Append(_pais);
            return sb.ToString();
        }
    }
}