using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Servicos
{
    public sealed class SessaoService
    {
        private readonly Dictionary<string, string> _porSessao = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _porApelido = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public void Registrar(string idSessao, string apelido)
        {
            _porSessao[idSessao] = apelido;
            _porApelido[apelido] = idSessao;
        }

        public void Remover(string idSessao)
        {
            if (_porSessao.TryGetValue(idSessao, out string apelido))
            {
                _porSessao.Remove(idSessao);
                _porApelido.Remove(apelido);
            }
        }

        // null = off-line
        public string ApelidoDe(string idSessao)
        {
            return _porSessao.TryGetValue(idSessao, out string apelido) ? apelido : null;
        }

        public string SessaoDe(string apelido)
        {
            return _porApelido.TryGetValue(apelido, out string idSessao) ? idSessao : null;
        }

        public IReadOnlyList<string> TodasExceto(string idSessao)
        {
            List<string> sessoes = new List<string>();
            foreach (string id in _porSessao.Keys)
            {
                if (id != idSessao)
                    sessoes.Add(id);
            }
            return sessoes;
        }
    }
}
