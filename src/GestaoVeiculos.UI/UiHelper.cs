namespace GestaoVeiculos.UI;

internal static class UiHelper
{
    public static void Aviso(string mensagem)
    {
        MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Sucesso(string mensagem)
    {
        MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static bool Confirmar(string mensagem)
    {
        DialogResult resposta = MessageBox.Show(mensagem, "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        return resposta == DialogResult.Yes;
    }

    public static Label CriarRotulo(string texto, int x, int y)
    {
        return new Label { Text = texto, Left = x, Top = y, AutoSize = true };
    }

    public static Button CriarBotao(string texto, int x, int y, EventHandler aoClicar)
    {
        var botao = new Button { Text = texto, Left = x, Top = y, Width = 100, Height = 30 };
        botao.Click += aoClicar;
        return botao;
    }

    public static DataGridView CriarGrade(int x, int y, int largura, int altura)
    {
        return new DataGridView
        {
            Left = x,
            Top = y,
            Width = largura,
            Height = altura,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };
    }
}