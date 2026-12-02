using GestaoVeiculos.Business;

namespace GestaoVeiculos.UI
{
    public partial class FrmPrincipal : Form
    {
        private readonly MarcaService _marcaService;
        private readonly VeiculoService _veiculoService;

        public FrmPrincipal(MarcaService marcaService, VeiculoService veiculoService)
        {
            InitializeComponent();

            _marcaService = marcaService;
            _veiculoService = veiculoService;

            Text = "Gestão de Veículos";
            StartPosition = FormStartPosition.CenterScreen;

            var menu = new MenuStrip();
            var menusCadastros = new ToolStripMenuItem("Cadastros");
            var itemMarcas = new ToolStripMenuItem("Marcas", null, (sender, e) => AbrirMarcas());

            menusCadastros.DropDownItems.Add(itemMarcas);
            menu.Items.Add(menusCadastros);

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void AbrirMarcas()
        {
            using var tela = new FrmMarcas(_marcaService);
            tela.ShowDialog(this);
        }
    }
}

