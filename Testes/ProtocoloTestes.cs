using Nucleo.entidades;
using Nucleo.protocolo;

namespace Testes
{
    public class ProtocoloTestes
    {
        [Theory]
        [InlineData("Tkacz", true)]
        [InlineData("Vitao", true)]
        [InlineData("ab", false)]
        [InlineData("user@mail", false)]
        [InlineData("", false)]
        public void ValidarApelido_DeveRespeitarRegras(string apelido, bool esperado)
        {
            bool resultado = Usuario.EhValido(apelido);
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void SerializarEInterpretar_DeveManterCamposIntactos()
        {
            string idSessao = Guid.NewGuid().ToString();
            string linha = ProtocoloSerializador.Serializar(idSessao, "LOGIN", "1", "Tkacz");

            Comando cmd = ProtocoloParser.Interpretar(linha);

            Assert.Equal(idSessao, cmd.IdSessao);
            Assert.Equal("LOGIN", cmd.Tipo);
            Assert.Equal("Tkacz", cmd.Campos[0]);
        }
    }
}
