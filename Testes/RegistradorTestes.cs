using Infraestrutura.comunicacao;

namespace Testes
{
    public class RegistradorTestes : IDisposable
    {
        private readonly string _pasta = Path.Combine(Path.GetTempPath(), "MensageiroIF_Log_" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_pasta))
                Directory.Delete(_pasta, true);
        }

        [Fact]
        public void Canal_registrado_grava_o_que_recebe_e_o_que_envia()
        {
            string caminho = Path.Combine(_pasta, "historico.txt");
            var barramento = new BarramentoEmMemoria();
            var canal = new CanalServidorRegistrado(barramento, new RegistradorDeProtocolo(caminho));

            string? recebida = null;
            canal.LinhaRecebida += l => recebida = l;
            string sessao = Guid.NewGuid().ToString();

            barramento.EnviarAoServidor("MSG1|" + sessao + "|LOGIN|1|ana");
            canal.Enviar(sessao, "MSG1|" + sessao + "|OK|1|ana");

            string[] linhas = File.ReadAllLines(caminho);
            Assert.NotNull(recebida);
            Assert.Equal(2, linhas.Length);
            Assert.Contains("RECEBIDO", linhas[0]);
            Assert.Contains("LOGIN", linhas[0]);
            Assert.Contains("ENVIADO", linhas[1]);
            Assert.Contains("| OK", linhas[1]);
        }

        [Fact]
        public void Campos_muito_longos_sao_abreviados()
        {
            string caminho = Path.Combine(_pasta, "historico.txt");
            string sessao = Guid.NewGuid().ToString();

            new RegistradorDeProtocolo(caminho).Registrar("RECEBIDO",
                "MSG1|" + sessao + "|ARQUIVO|2|ana|legenda|foto.png|" + new string('A', 5000));

            string registro = File.ReadAllText(caminho);
            Assert.True(registro.Length < 500);
            Assert.Contains("(+4900)", registro);
        }
    }
}
