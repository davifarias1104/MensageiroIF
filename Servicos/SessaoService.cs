using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Servicos
{
    public sealed class SessaoService
    {
        private readonly Dictionary<string, string> _idSessao = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _apelido = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public void Registrar(string idSessao, string apelido)
        {
            _idSessao[idSessao] = apelido;
            _apelido[apelido] = idSessao;
        }

        public void Remover(string idSessao)
        {
            if (_idSessao.TryGetValue(idSessao, out var apelido))
            {
                _idSessao.Remove(idSessao);
                _apelido.Remove(apelido);
            }
        }

        // null = off-line
        public string ApelidoDe(string idSessao)
        {
            return _idSessao.TryGetValue(idSessao, out var apelido) ? apelido : null;
        }

        public string SessaoDe(string apelido)
        {
            return _apelido.TryGetValue(apelido, out var idSessao) ? idSessao : null;
        }

    }
}
