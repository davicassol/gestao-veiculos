using System.Text.Json;
using GestaoVeiculos.Business;
using GestaoVeiculos.Data;

namespace GestaoVeiculos.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            //erros não tratados dentro das telas
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => TratarErroInesperado(e.Exception);

            //erros não tratados fora das telas 
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                TratarErroInesperado(e.ExceptionObject as Exception);

            string? connectionString = LerConnectionString();
            if (connectionString == null)
            {
                return;
            }

            var conexao = new ConexaoBanco(connectionString);
            var marcaService = new MarcaService(new MarcaRepository(conexao));
            var veiculoService = new VeiculoService(new VeiculoRepository(conexao));

            Application.Run(new FrmPrincipal(marcaService, veiculoService));
        }

        private static string? LerConnectionString()
        {
            try
            {
                string caminho = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

                if (!File.Exists(caminho))
                {
                    MessageBox.Show(
                        "O arquivo appsettings.json não foi encontrado.\n\n" +
                        "Copie o arquivo appsettings.example.json, renomeie para appsettings.json " +
                        "e informe os dados de conexão do seu PostgreSQL.",
                        "Configuração",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return null;
                }

                using var documento = JsonDocument.Parse(File.ReadAllText(caminho));

                return documento.RootElement
                    .GetProperty("ConnectionStrings")
                    .GetProperty("GestaoVeiculos")
                    .GetString();
            }
            catch (Exception ex)
            {
                LogErros.Registrar(ex, "Falha ao ler o arquivo de configuração");

                MessageBox.Show(
                    "Não foi possível ler o arquivo appsettings.json. Verifique se ele está no formato correto.",
                    "Configuração",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
        }

        private static void TratarErroInesperado(Exception? erro)
        {
            if (erro != null)
            {
                LogErros.Registrar(erro, "Erro inesperado (não tratado)");
            }

            MessageBox.Show(
                "Ocorreu um erro inesperado. O problema foi registrado no log da aplicação.",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}