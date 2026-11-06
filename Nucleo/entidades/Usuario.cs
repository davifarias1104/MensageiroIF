using System;
using System.Text.RegularExpressions;

namespace Nucleo.entidades
{
    public class Usuario
    {
        private static readonly Regex Padrao = new Regex(@"^[A-Za-z0-9_]{3,20}$", RegexOptions.Compiled);

        public string Apelido { get; }

        public Usuario(string apelido)
        {
            if (!EhValido(apelido))
                throw new ArgumentException("Apelido deve ter 3 a 20 letras, números ou _.", nameof(apelido));
            Apelido = apelido;
        }

        public static bool EhValido(string apelido)
        {
            return apelido != null && Padrao.IsMatch(apelido);
        }

        public override string ToString()
        {
            return $"{Apelido}";
        }
    }
}
