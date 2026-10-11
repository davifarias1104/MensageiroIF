using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Usuario
    {
        public string Apelido { get; set; }
        public int Id { get; set; }

        public List<Usuario> Contatos { get; }

        public Usuario(string apelido, int id)
        {
            Apelido = apelido;
            Id = id;
            Contatos = new List<Usuario>();
        }

        public override bool Equals(object obj)
        {
            if (obj is Usuario outro)
            {
                return Apelido == outro.Apelido;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Apelido.GetHashCode();
        }

        public override string ToString()
        {
            return Apelido;
        }
    }
}
