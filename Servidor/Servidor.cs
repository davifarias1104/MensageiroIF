using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor
{
    public class Servidor
    {
        private RegistradorDeLog log = new RegistradorDeLog();

        private Dictionary<string, Usuario> usuarios;

        public Servidor()
        {
            usuarios = new Dictionary<string, Usuario>();
        }

        public void CadastrarUsuario(Usuario usuario)
        {
            usuarios.Add(usuario.Apelido, usuario);
            log.Registrar("Usuário cadastrado: " + usuario.Apelido);
        }

        public Usuario BuscarUsuario(string apelido)
        {
            if (usuarios.ContainsKey(apelido))
            {
                return usuarios[apelido];
            }

            return null;
        }
    }
}
