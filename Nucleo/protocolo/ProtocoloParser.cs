using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Nucleo.entidades;
using Nucleo.excecoes;

namespace Nucleo.protocolo
{
    public class ProtocoloParser
    {
        public static Comando Interpretar(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                throw new FormatoInvalidoException("Linha vazia.");

            var partes = Dividir(linha);
            if (partes.Count < 4 || partes[0] != ProtocoloSerializador.Versao)
                throw new FormatoInvalidoException("Versão ou cabeçalho inválido.");

            if (!Guid.TryParse(partes[1], out _))
                throw new FormatoInvalidoException("Identificador de sessão inválido.");

            if (string.IsNullOrWhiteSpace(partes[2]))
                throw new FormatoInvalidoException("Tipo de comando ausente.");

            // Não é necessário checar a mensagem, pois o proprio Forms faz a checagem.

            return new Comando(partes[1], partes[2], partes[3], partes.Skip(4).ToList());
        }

        public static Mensagem InterpretarMensagem(IReadOnlyList<string> c)
        {
            if (c.Count != 6)
                throw new FormatoInvalidoException("MENSAGEM exige 6 campos.");

            if (!DateTime.TryParse(c[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var data))
                throw new FormatoInvalidoException("Data/hora inválida.");

            switch (c[0])
            {
                case "TEXTO":
                    return new MensagemTexto(c[1], c[2], data, c[4]);
                case "ARQUIVO":
                    return new MensagemArquivo(c[1], c[2], data, c[4], c[5]);
                case "SISTEMA":
                    return new MensagemSistema(c[2], data, c[4]);
                default:
                    throw new FormatoInvalidoException($"Tipo de mensagem desconhecido: {c[0]}");
            }
        }

        private static List<string> Dividir(string linha)
        {
            var campos = new List<string>();
            var atual = new System.Text.StringBuilder();

            for (int i = 0; i < linha.Length; i++)
            {
                char ch = linha[i];
                if (ch == '\\')
                {
                    if (++i >= linha.Length)
                        throw new FormatoInvalidoException("Escape incompleto.");

                    char caractereEscape;

                    switch (linha[i])
                    {
                        case '\\':
                            caractereEscape = '\\';
                            break;
                        case '|':
                            caractereEscape = '|';
                            break;
                        case 'n':
                            caractereEscape = '\n';
                            break;
                        default:
                            throw new FormatoInvalidoException("Sequência de escape inválida.");
                    }

                    atual.Append(caractereEscape);
                }
                else if (ch == '|')
                {
                    campos.Add(atual.ToString());
                    atual.Clear();
                }
                else
                    atual.Append(ch);
            }
            campos.Add(atual.ToString());

            return campos;
        }
    }
}
