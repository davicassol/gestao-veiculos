using GestaoVeiculos.Business;
using GestaoVeiculos.Models;

namespace GestaoVeiculos.UI;

public class FrmVeiculos : Form
{
    private readonly VeiculoService _veiculoService;
    private readonly MarcaService _marcaService;
    private Veiculo? _veiculoSelecionado;

    private readonly ComboBox cboTipo = new ComboBox
    {
        Left = 20,
        Top = 42,
        Width = 130,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    private readonly TextBox txtPlaca = new TextBox { Left = 170, Top = 42, Width = 110 };
    private readonly TextBox txtModelo = new TextBox { Left = 300, Top = 42, Width = 180 };
    private readonly TextBox txtAno = new TextBox { Left = 500, Top = 42, Width = 70 };
    private readonly ComboBox cboMarca = new ComboBox
    {
        Left = 590,
        Top = 42,
        Width = 150,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    private readonly DataGridView dgvVeiculos = UiHelper.CriarGrade(20, 135, 720, 365);

    public FrmVeiculos(VeiculoService veiculoService, MarcaService marcaService)
    {
        _veiculoService = veiculoService;
        _marcaService = marcaService;

        Text = "Cadastro de Veículos";
        ClientSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterParent;

        cboTipo.Items.AddRange(new object[] { "Carro", "Moto", "Caminhão" });

        Controls.Add(UiHelper.CriarRotulo("Tipo:", 20, 22));
        Controls.Add(cboTipo);
        Controls.Add(UiHelper.CriarRotulo("Placa:", 170, 22));
        Controls.Add(txtPlaca);
        Controls.Add(UiHelper.CriarRotulo("Modelo:", 300, 22));
        Controls.Add(txtModelo);
        Controls.Add(UiHelper.CriarRotulo("Ano:", 500, 22));
        Controls.Add(txtAno);
        Controls.Add(UiHelper.CriarRotulo("Marca:", 590, 22));
        Controls.Add(cboMarca);

        Controls.Add(UiHelper.CriarBotao("Inserir", 20, 90, BtnInserir_Click));
        Controls.Add(UiHelper.CriarBotao("Alterar", 130, 90, BtnAlterar_Click));
        Controls.Add(UiHelper.CriarBotao("Excluir", 240, 90, BtnExcluir_Click));
        Controls.Add(UiHelper.CriarBotao("Limpar", 350, 90, BtnLimpar_Click));

        dgvVeiculos.CellClick += DgvVeiculos_CellClick;
        Controls.Add(dgvVeiculos);

        Load += (sender, e) =>
        {
            CarregarMarcas();
            CarregarVeiculos();
        };
    }

    private void BtnInserir_Click(object? sender, EventArgs e)
    {
        Veiculo? veiculo = CriarVeiculoDoFormulario();
        if (veiculo == null)
        {
            return;
        }

        try
        {
            _veiculoService.Inserir(veiculo);

            UiHelper.Sucesso("Veículo cadastrado com sucesso.");
            CarregarVeiculos();
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }
    }

    private void BtnAlterar_Click(object? sender, EventArgs e)
    {
        if (_veiculoSelecionado == null)
        {
            UiHelper.Aviso("Selecione um veículo na lista para alterar.");
            return;
        }

        Veiculo? veiculo = CriarVeiculoDoFormulario();
        if (veiculo == null)
        {
            return;
        }

        veiculo.Codigo = _veiculoSelecionado.Codigo;

        try
        {
            _veiculoService.Alterar(veiculo);

            UiHelper.Sucesso("Veículo alterado com sucesso.");
            CarregarVeiculos();
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }
    }

    private void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_veiculoSelecionado == null)
        {
            UiHelper.Aviso("Selecione um veículo na lista para excluir.");
            return;
        }

        if (!UiHelper.Confirmar($"Deseja realmente excluir o veículo de placa '{_veiculoSelecionado.Placa}'?"))
        {
            return;
        }

        try
        {
            _veiculoService.Excluir(_veiculoSelecionado.Codigo);

            UiHelper.Sucesso("Veículo excluído com sucesso.");
            CarregarVeiculos();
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

    private void DgvVeiculos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        _veiculoSelecionado = dgvVeiculos.Rows[e.RowIndex].DataBoundItem as Veiculo;
        if (_veiculoSelecionado == null)
        {
            return;
        }

        cboTipo.SelectedItem = ObterNomeDoTipo(_veiculoSelecionado);
        txtPlaca.Text = _veiculoSelecionado.Placa;
        txtModelo.Text = _veiculoSelecionado.Modelo;
        txtAno.Text = _veiculoSelecionado.Ano.ToString();
        cboMarca.SelectedValue = _veiculoSelecionado.Marca.Codigo;
    }

    private Veiculo? CriarVeiculoDoFormulario()
    {
        Veiculo veiculo;

        switch (cboTipo.SelectedItem as string)
        {
            case "Carro":
                veiculo = new Carro();
                break;
            case "Moto":
                veiculo = new Moto();
                break;
            case "Caminhão":
                veiculo = new Caminhao();
                break;
            default:
                UiHelper.Aviso("Selecione o tipo do veículo.");
                return null;
        }

        if (!int.TryParse(txtAno.Text.Trim(), out int ano))
        {
            UiHelper.Aviso("Informe o ano usando apenas números.");
            return null;
        }

        veiculo.Placa = txtPlaca.Text.Trim();
        veiculo.Modelo = txtModelo.Text.Trim();
        veiculo.Ano = ano;
        veiculo.Marca = cboMarca.SelectedItem as Marca ?? new Marca();

        return veiculo;
    }

    private static string ObterNomeDoTipo(Veiculo veiculo)
    {
        if (veiculo is Carro)
        {
            return "Carro";
        }

        if (veiculo is Moto)
        {
            return "Moto";
        }

        return "Caminhão";
    }

    private void CarregarMarcas()
    {
        try
        {
            cboMarca.DisplayMember = "Nome";
            cboMarca.ValueMember = "Codigo";
            cboMarca.DataSource = _marcaService.Listar();
            cboMarca.SelectedIndex = -1;
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }
    }

    private void CarregarVeiculos()
    {
        try
        {
            dgvVeiculos.DataSource = _veiculoService.Listar();
            dgvVeiculos.Columns["Codigo"]!.HeaderText = "Código";
        }
        catch (RegraNegocioException ex)
        {
            UiHelper.Aviso(ex.Message);
        }

        LimparCampos();
    }

    private void LimparCampos()
    {
        cboTipo.SelectedIndex = -1;
        txtPlaca.Clear();
        txtModelo.Clear();
        txtAno.Clear();
        cboMarca.SelectedIndex = -1;
        _veiculoSelecionado = null;
        dgvVeiculos.ClearSelection();
    }
}