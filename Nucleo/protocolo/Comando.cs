using System;
using System.Collections.Generic;
using System.Linq;

namespace Nucleo.protocolo
{
    public sealed class Comando : IEquatable<Comando>
    {
        // Propriedades somente leitura
        public string IDSessao { get; }
        public string Tipo { get; }
        public string IDReq { get; }
        public IReadOnlyList<string> Campos { get; }

        // Construtor principal
        public Comando(string idSessao, string tipo, string idReq, IReadOnlyList<string> campos)
        {
            IDSessao = idSessao;
            Tipo = tipo;
            IDReq = idReq;
            Campos = campos;
        }

        // Implementação da igualdade baseada em valores
        public bool Equals(Comando other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            // Compara as strings normalmente
            bool propriedadesIguais = IDSessao == other.IDSessao &&
                                      Tipo == other.Tipo &&
                                      IDReq == other.IDReq;

            // Compara os itens de dentro das listas (Exatamente como o record faz)
            bool camposIguais = AmbosSaoNulosOuIguais(Campos, other.Campos);

            return propriedadesIguais && camposIguais;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Comando);
        }

        // Gerador de HashCode robusto para coleções
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (IDSessao?.GetHashCode() ?? 0);
                hash = hash * 23 + (Tipo?.GetHashCode() ?? 0);
                hash = hash * 23 + (IDReq?.GetHashCode() ?? 0);

                // Incorpora o hash de cada elemento da lista
                if (Campos != null)
                {
                    foreach (var campo in Campos)
                    {
                        hash = hash * 23 + (campo?.GetHashCode() ?? 0);
                    }
                }
                return hash;
            }
        }

        // Sobrecarga de operadores (== e !=)
        public static bool operator == (Comando left, Comando right)
        {
            if (left is null) return right is null;
            return left.Equals(right);
        }

        public static bool operator != (Comando left, Comando right)
        {
            return !(left == right);
        }

        // Método auxiliar privado para comparar as listas item por item
        private static bool AmbosSaoNulosOuIguais(IReadOnlyList<string> a, IReadOnlyList<string> b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            return a.SequenceEqual(b);
        }

        // Desconstrutor posicional opcional
        public void Deconstruct(out string idSessao, out string tipo, out string idReq, out IReadOnlyList<string> campos)
        {
            idSessao = IDSessao;
            tipo = Tipo;
            idReq = IDReq;
            campos = Campos;
        }
    }
}
