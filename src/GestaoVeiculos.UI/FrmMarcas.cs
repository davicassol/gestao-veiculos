using GestaoVeiculos.Business;
using GestaoVeiculos.Models;

namespace GestaoVeiculos.UI;

public class FrmMarcas : Form
{
    private readonly MarcaService _marcaService;
    private Marca? _marcaSelecionada;

    private readonly TextBox txtNome = new TextBox { Left = 20, Top = 42, Width = 320 };
    private readonly DataGridView dgvMarcas = UiHelper.CriarGrade(20, 130, 540, 270);

    public FrmMarcas(MarcaService marcaService)
    {
        _marcaService = marcaService;
        Text = "Cadastro de Marcas";
        ClientSize = new Size(580, 420);
        StartPosition = FormStartPosition.CenterParent;

        Controls.Add(UiHelper.CriarRotulo("Nome:", 20, 22));
        Controls.Add(txtNome);
        Controls.Add(UiHelper.CriarBotao("Inserir", 20, 80, BtnInserir_Click));
        Controls.Add(UiHelper.CriarBotao("Alterar", 130, 80, BtnAlterar_Click));
        Controls.Add(UiHelper.CriarBotao("Excluir", 240, 80, BtnExcluir_Click));
        Controls.Add(UiHelper.CriarBotao("Limpar", 350, 80, BtnLimpar_Click));

        dgvMarcas.CellClick += DgvMarcas_CellClick;
        Controls.Add(dgvMarcas);

        Load += (sender, e) => CarregarMarcas();
    }

    private void BtnInserir_Click(object? sender, EventArgs e)
    {
        try
        {
            var marca = new Marca { Nome = txtNome.Text.Trim() };
            _marcaService.Inserir(marca);

            UiHelper.Sucesso("Marca cadastrada com sucesso!");
            CarregarMarcas();
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }
    }

    private void BtnAlterar_Click(object? sender, EventArgs e)
    {
        if (_marcaSelecionada == null)
        {
            UiHelper.Aviso("Selecione uma marca na lista para alterar.");
            return;
        }
        try
        {
            var marca = new Marca
            {
                Codigo = _marcaSelecionada.Codigo,
                Nome = txtNome.Text.Trim()
            };
            _marcaService.Alterar(marca);

            UiHelper.Sucesso("Marca alterada com sucesso!");
            CarregarMarcas();
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }
    }

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_marcaSelecionada == null)
        {
            UiHelper.Aviso("Selecione uma marca na lista para exluiur.");
            return;
        }

        if (!UiHelper.Confirmar($"Deseja realmente excluir a marca '{_marcaSelecionada.Nome}'?"))
        {
            return;
        }

        try
        {
            _marcaService.Excluir(_marcaSelecionada.Codigo);

            UiHelper.Sucesso("Marca excluída com sucesso!");
            CarregarMarcas();
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }

    }

    private void BtnLimpar_Click(object? sender, EventArgs e)
    {
        LimparCampos();
    }

    private void DgvMarcas_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        _marcaSelecionada = dgvMarcas.Rows[e.RowIndex].DataBoundItem as Marca;
        txtNome.Text = _marcaSelecionada?.Nome ?? string.Empty;
    }

    private void CarregarMarcas()
    {
        try
        {
            dgvMarcas.DataSource = _marcaService.Listar();
            dgvMarcas.Columns["Codigo"]!.HeaderText = "Código";
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }
        LimparCampos();
    }

    private void LimparCampos()
    {
        txtNome.Clear();
        _marcaSelecionada = null;
        dgvMarcas.ClearSelection();
    }
}