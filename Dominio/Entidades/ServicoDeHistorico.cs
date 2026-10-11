using System;
using System.Collections.Generic;

namespace Dominio
{
    public class ServicoDeHistorico
    {
        private IRepositorioDeMensagens repo;

        public ServicoDeHistorico(IRepositorioDeMensagens r)
        {
            repo = r;
        }

        public void Registrar(string texto, Usuario autor)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new MensagemInvalidaException("A mensagem esta vazia.");

            if (texto.Length > 250)
                throw new MensagemInvalidaException("A mensagem passa de 250 caracteres.");

            repo.Guardar(new MensagemTexto(autor, texto));
        }

        public List<Mensagem> ObterHistorico()
        {
            return repo.Listar();
        }

        public int Resumo()
        {
            return repo.Listar().Count;
        }
    }
}
