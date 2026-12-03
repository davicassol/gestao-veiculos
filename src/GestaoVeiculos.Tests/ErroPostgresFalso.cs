using Npgsql;

namespace GestaoVeiculos.Tests;

// cria um erro do PostgreSQL com o código e o nome da regra
public static class ErroPostgresFalso
{
    public static PostgresException Criar(string sqlState, string? nomeDaRegra = null)
    {
        return new PostgresException(
            messageText: "Erro simulado para teste",
            severity: "ERROR",
            invariantSeverity: "ERROR",
            sqlState: sqlState,
            constraintName: nomeDaRegra);
    }
}