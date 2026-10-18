using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IRepositorioDeMensagens
    {
        void Guardar(Mensagem m);
        List<Mensagem> Listar();
    }
}
