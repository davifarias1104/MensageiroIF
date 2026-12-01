using Cliente.servicos;
using Infraestrutura.persistencia;
using Nucleo.entidades;
using Servicos;
using Servicos.comandos;

namespace Testes
{
    public sealed class FluxoCompletoTestes : IDisposable
    {
        private readonly string _pastaTemporaria;
        private readonly BarramentoEmMemoria _canalServidor;
        private readonly ClienteService _clienteTkacz;
        private readonly ClienteService _clienteVitao;

        public FluxoCompletoTestes()
        {
            // Cria uma pasta isolada para cada execução de teste
            _pastaTemporaria = Path.Combine(Path.GetTempPath(), "MensageiroIF_Debug_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_pastaTemporaria);

            // Monta a composição real do Servidor (igual ao Servidor/program.cs)
            var repositorio = new RepositorioEmArquivo(_pastaTemporaria);
            var sessoes = new SessaoService();
            _canalServidor = new BarramentoEmMemoria();
            var roteador = new Roteador(sessoes, _canalServidor);
            var avisos = new AvisoService(sessoes, roteador);
            var conversas = new ConversaService(repositorio);
            var mensagens = new MensagemService(repositorio, conversas, roteador);

            var despachante = new DespachanteDeComandos(sessoes, _canalServidor, new IManipuladorComando[]
            {
                new LoginComando(sessoes, repositorio, roteador, avisos),
                new SairComando(sessoes, roteador, avisos),
                new EnviarComando(mensagens),
                new ArquivoComando(mensagens, _pastaTemporaria),
                new BaixarComando(_pastaTemporaria),
                new ConversasComando(repositorio),
                new ContatosComando(repositorio),
                new HistoricoComando(repositorio, repositorio),
                new StatusComando(sessoes)
            });

            _canalServidor.LinhaRecebida += despachante.Processar;

            // Cria dois clientes reais conectados ao servidor
            _clienteTkacz = new ClienteService(_canalServidor.CriarCliente());
            _clienteVitao = new ClienteService(_canalServidor.CriarCliente());
        }

        [Fact]
        public async Task Login_Presenca_de_Mensagem_e_Historico()
        {
            // Variáveis para capturar eventos assíncronos recebidos pelo Tkacz
            string? presencaRecebidaApelido = null;
            bool? presencaRecebidaOnline = null;
            Mensagem? mensagemRecebidaPorTkacz = null;

            _clienteTkacz.PresencaAlterada += (apelido, online) =>
            {
                presencaRecebidaApelido = apelido;
                presencaRecebidaOnline = online;
            };
            _clienteTkacz.MensagemRecebida += msg => mensagemRecebidaPorTkacz = msg;

            // 1. Tkacz faz login primeiro
            var respLogin1 = await _clienteTkacz.PedidoAsync(r => r.Tipo, "LOGIN", "Tkacz");
            Assert.Equal("OK", respLogin1);

            // 2. Vitao faz login -> Tkacz deve ser notificado automaticamente que Vitao está ONLINE
            var respLogin2 = await _clienteVitao.PedidoAsync(r => r.Tipo, "LOGIN", "Vitao");
            Assert.Equal("OK", respLogin2);
            Assert.Equal("Vitao", presencaRecebidaApelido);
            Assert.True(presencaRecebidaOnline);

            // 3. Consulta explícita de STATUS deve retornar ONLINE
            var statusVitao = await _clienteTkacz.PedidoAsync(r => r.Campos[0], "STATUS", "Vitao");
            Assert.Equal("ONLINE", statusVitao);

            // 4. Vitao envia uma mensagem para Tkacz -> Tkacz deve receber via evento MensagemRecebida
            await _clienteVitao.PedidoAsync(r => r, "ENVIAR", "Tkacz", "TEXTO", "Fala Tkacz!", "");
            Assert.NotNull(mensagemRecebidaPorTkacz);
            Assert.Equal("Vitao", mensagemRecebidaPorTkacz!.Remetente);
            Assert.Equal("Fala Tkacz!", mensagemRecebidaPorTkacz.Conteudo);

            // 5. Histórico persistido em disco deve conter a mensagem trocada
            var historico = await _clienteTkacz.PedidoAsync(r => r.Campos, "HISTORICO", "Vitao");
            Assert.Single(historico);
            Assert.Contains("Fala Tkacz!", historico[0]);

            // 6. Vitao sai -> Tkacz deve receber evento PRESENCA com online = false
            await _clienteVitao.PedidoAsync(r => r, "SAIR");
            Assert.Equal("Vitao", presencaRecebidaApelido);
            Assert.False(presencaRecebidaOnline);
        }

        [Fact]
        public async Task Envio_e_Download_de_Arquivo()
        {
            Mensagem? mensagemRecebida = null;
            _clienteTkacz.MensagemRecebida += msg => mensagemRecebida = msg;

            // 1. Login dos dois usuários
            await _clienteTkacz.PedidoAsync(r => r.Tipo, "LOGIN", "Tkacz");
            await _clienteVitao.PedidoAsync(r => r.Tipo, "LOGIN", "Vitao");

            // 2. Prepara um arquivo fictício em memória (ex: um relatório com acentuação)
            string nomeOriginal = "relatorio_final.txt";
            string legenda = "Segue o relatório pronto";
            byte[] bytesOriginais = System.Text.Encoding.UTF8.GetBytes("Conteúdo confidencial do teste 123!");
            string base64Envio = Convert.ToBase64String(bytesOriginais);

            // 3. Vitao envia o arquivo para Tkacz (usando o mesmo Tipo configurado no seu comando)
            var respEnvio = await _clienteVitao.PedidoAsync(
                r => r.Campos,
                "ARQUIVO",
                "Tkacz",
                legenda,
                nomeOriginal,
                base64Envio);

            // 4. Valida se o Tkacz recebeu o evento em tempo real com o nome único gerado no servidor
            Assert.NotNull(mensagemRecebida);
            Assert.Equal("Vitao", mensagemRecebida!.Remetente);
            Assert.Contains(legenda, mensagemRecebida.Conteudo);
            Assert.False(string.IsNullOrWhiteSpace(mensagemRecebida.NomeArquivo));

            // 5. Tkacz baixa o arquivo usando o NomeArquivo recebido na mensagem
            var respDownload = await _clienteTkacz.PedidoAsync(
                r => r.Campos,
                "BAIXAR",
                mensagemRecebida.NomeArquivo!);

            string nomeBaixado = respDownload[0];
            byte[] bytesBaixados = Convert.FromBase64String(respDownload[1]);

            // 6. Garante que o nome original e os bytes baixados são idênticos aos enviados
            Assert.Equal(nomeOriginal, nomeBaixado);
            Assert.Equal(bytesOriginais, bytesBaixados);
        }


        [Fact]
        public async Task Login_com_apelido_em_uso_deve_ser_recusado()
        {
            await _clienteTkacz.PedidoAsync(r => r, "LOGIN", "Tkacz");

            var erro = await Assert.ThrowsAsync<ErroDoServidorException>(
                () => _clienteVitao.PedidoAsync(r => r, "LOGIN", "tkacz"));

            Assert.Equal("APELIDO_EM_USO", erro.Codigo);
        }

        [Fact]
        public async Task Entrada_e_saida_geram_aviso_do_sistema()
        {
            var avisos = new List<Mensagem>();
            _clienteTkacz.MensagemRecebida += m => avisos.Add(m);

            await _clienteTkacz.PedidoAsync(r => r, "LOGIN", "Tkacz");
            await _clienteVitao.PedidoAsync(r => r, "LOGIN", "Vitao");
            await _clienteVitao.PedidoAsync(r => r, "SAIR");

            Assert.Equal(2, avisos.Count);
            Assert.All(avisos, a => Assert.Equal(Mensagem.TipoMensagem.Sistema, a.Tipo));
            Assert.Contains("entrou", avisos[0].Conteudo);
            Assert.Contains("saiu", avisos[1].Conteudo);
        }

        [Fact]
        public async Task Conversas_listam_quem_trocou_mensagens()
        {
            await _clienteTkacz.PedidoAsync(r => r, "LOGIN", "Tkacz");
            await _clienteVitao.PedidoAsync(r => r, "LOGIN", "Vitao");

            Assert.Empty(await _clienteTkacz.PedidoAsync(r => r.Campos, "CONVERSAS"));

            await _clienteVitao.PedidoAsync(r => r, "ENVIAR", "Tkacz", "TEXTO", "oi", "");

            var conversas = await _clienteTkacz.PedidoAsync(r => r.Campos, "CONVERSAS");
            Assert.Single(conversas);
            Assert.Equal("Vitao", conversas[0]);
        }

        public void Dispose()
        {
            // Limpa a pasta temporária após o teste terminar
            if (Directory.Exists(_pastaTemporaria))
                Directory.Delete(_pastaTemporaria, recursive: true);
        }
    }
}
