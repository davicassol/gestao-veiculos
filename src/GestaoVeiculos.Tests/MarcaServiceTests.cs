using GestaoVeiculos.Business;
using GestaoVeiculos.Data;
using Moq;
using Xunit;

namespace GestaoVeiculos.Tests;

public class MarcaServiceTests
{
    // REGRA VALIDADA (Cadastro de Marcas):
    // "Não permitir excluir marcas vinculadas a veículos".
    // o banco recusa a exclusão e o service deve devolver uma mensagem ao usuário
    [Fact]
    public void Excluir_MarcaVinculadaAVeiculo_DeveLancarMensagem()
    {
        // Arrange: repositório falso que simula o erro do banco
        var repositorio = new Mock<IMarcaRepository>();
        repositorio
            .Setup(r => r.Excluir(It.IsAny<int>()))
            .Throws(ErroPostgresFalso.Criar("23001", "fk_veiculo_marca"));

        var service = new MarcaService(repositorio.Object);

        // tenta excluir a marca de código 1
        var erro = Assert.Throws<RegraNegocioException>(() => service.Excluir(1));

        // a mensagem mostrada ao usuário é a esperada
        Assert.Equal(
            "Não é possível excluir esta marca porque existem veículos vinculados a ela.",
            erro.Message);
    }
}