using Servicos;

namespace Testes
{
    public class SessaoTestes
    {
        [Fact]
        public void RegistrarERemover_DeveAtualizarStatusOnline()
        {
            var sessoes = new SessaoService();
            string id = Guid.NewGuid().ToString();

            // 1. Faz login
            sessoes.Registrar(id, "Tkacz");
            Assert.Equal("Tkacz", sessoes.ApelidoDe(id));
            Assert.Equal(id, sessoes.SessaoDe("Tkacz"));

            // 2. Faz logout
            sessoes.Remover(id);
            Assert.Null(sessoes.ApelidoDe(id));
            Assert.Null(sessoes.SessaoDe("Tkacz"));
        }
    }
}
