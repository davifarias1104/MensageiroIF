using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace Servicos.comandos
{
    public sealed class DespachanteDeComandos
    {
        private readonly Dictionary<string, IManipuladorComando> _manipuladores;
        private readonly SessaoService _sessoes;
        private readonly ICanalServidor _canal;

        public DespachanteDeComandos(SessaoService sessoes, ICanalServidor canal, IEnumerable<IManipuladorComando> manipuladores)
        {
            _sessoes = sessoes;
            _canal = canal;
            _manipuladores = manipuladores.ToDictionary(m => m.Tipo, StringComparer.Ordinal);
        }
        
        public void Processar(string linha)
        {
            string idSessao = null;
            string idReq = "0";

            try
            {
                var cmd = ProtocoloParser.Interpretar(linha);
                idSessao = cmd.IdSessao;
                idReq = cmd.IdReq;

                if (!_manipuladores.TryGetValue(cmd.Tipo, out var manipulador))
                    throw new FormatoInvalidoException($"Comando desconhecido: {cmd.Tipo}");

                var apelido = _sessoes.ApelidoDe(cmd.IdSessao);

                if (manipulador.AutenticacaoNecessaria && apelido is null)
                     throw new NaoAutenticadoException();

                // Teste de salvamento
                File.AppendAllText("protocolo_servidor.txt", $"{cmd.Tipo}|{cmd.IdSessao}|{cmd.IdReq}|{cmd.Campos}");

                var dados = manipulador.Executar(cmd, apelido);
                Responder(idSessao, ProtocoloSerializador.Serializar(idSessao, "OK", idReq, dados.ToArray()));
            }
            catch (MensageiroException ex)
            {
                ResponderErro(idSessao, idReq, ex.Codigo, ex.Message, linha);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                ResponderErro(idSessao, idReq, CodigosErro.ErroInterno, "Erro interno do servidor.", linha);
            }
        }

        private void ResponderErro(string idSessao, string idReq, string codigo, string descricao, string linhaOriginal)
        {
            if (idSessao is null)
            {
                Console.Error.WriteLine($"[recusada, sem sessão identificável] {codigo}: {linhaOriginal}");
                return;
            }
            Responder(idSessao, ProtocoloSerializador.Serializar(idSessao, "ERRO", idReq, codigo, descricao));
        }

        private void Responder(string idSessao, string linha)
        {
            try
            {
                _canal.Enviar(idSessao, linha);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[falha ao responder] {ex.Message}");
            }
        }
    }
}
