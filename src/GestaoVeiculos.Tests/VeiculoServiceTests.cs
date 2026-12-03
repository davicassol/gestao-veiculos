using GestaoVeiculos.Business;
using GestaoVeiculos.Data;
using GestaoVeiculos.Models;
using Moq;
using Xunit;

namespace GestaoVeiculos.Tests;

public class VeiculoServiceTests
{
    // REGRA VALIDADA (Cadastro de Veículos / Regras de Negócio):
    // "Placa obrigatória e única".
    // o banco recusa a placa repetida e o Service deve devolver uma mensagem ao usuário
    [Fact]
    public void Inserir_PlacaDuplicada_DeveLancarMensagem()
    {
        // repositório falso que simula o erro do banco
        var repositorio = new Mock<IVeiculoRepository>();
        repositorio
            .Setup(r => r.Inserir(It.IsAny<Veiculo>()))
            .Throws(ErroPostgresFalso.Criar("23505", "uq_veiculo_placa"));

        var service = new VeiculoService(repositorio.Object);

        var veiculo = new Carro
        {
            Placa = "ABC1D23",
            Modelo = "Uno",
            Ano = 2010,
            Marca = new Marca { Codigo = 1, Nome = "Fiat" }
        };

        //tenta inserir um veículo com placa que já existe
        var erro = Assert.Throws<RegraNegocioException>(() => service.Inserir(veiculo));

        // a mensagem mostrada ao usuário é a esperada
        Assert.Equal("Já existe um veículo com esta placa.", erro.Message);
    }
}