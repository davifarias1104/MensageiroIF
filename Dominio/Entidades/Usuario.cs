using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entidades
{
    public class Usuario
    {
        public string Apelido { get; private set; }
        public bool Online { get; private set; }

        public Usuario(string apelido, int id)
        {
            if (string.IsNullOrWhiteSpace(apelido))
                throw new ArgumentException("Apelido inválido.");

            Apelido = apelido;
            Online = false;
        }

        public void Entrar()
        {
            Online = true;
        }

        public void Sair()
        {
            Online = false;
        }
    }
}
