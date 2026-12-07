using System.Security.Cryptography;

namespace SistemaVendas
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            menuStrip1.Enabled = false;

            FrmLogin login = new FrmLogin();
            login.MdiParent = this;
            login.Dock = DockStyle.Fill;
            login.Show();

            toolStripStatusLabel1.Text = $"Aguardando Login";
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCliente cliente = new FrmCliente();
            cliente.MdiParent = this;
            cliente.Show();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProduto produto = new FrmProduto();
            produto.MdiParent = this;
            produto.Show();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategoria categoria = new FrmCategoria();
            categoria.MdiParent = this;
            categoria.Show();
        }

        private void realizarVendaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmVendas vendas = new FrmVendas();
            vendas.MdiParent = this;
            vendas.Show();
        }

        private void usuáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsuario usuario = new FrmUsuario();
            usuario.MdiParent = this;
            usuario.Show();
        }

        private void verFaturamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmFaturamento faturamento = new FrmFaturamento();
            faturamento.MdiParent = this;
            faturamento.Show();
        }

        private void horizontalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void verticalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void cascataToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void fecharTodasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void sobreToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema desenvolvido por: \nCarlos Eduardo, \nGustavo Soares, \nJúlio Arthur", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void sairToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult sair = MessageBox.Show("Deseja Desconectar o Usuário?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (sair == DialogResult.Yes)
            {
                menuStrip1.Enabled = false;

                foreach (Form childForm in MdiChildren)
                {
                    childForm.Close();
                }

                FrmLogin login = new FrmLogin();
                login.MdiParent = this;
                login.Dock = DockStyle.Fill;
                login.Show();

                toolStripStatusLabel1.Text = $"Aguardando Login";
            }
        }

        private void desconectarEFecharToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult sair = MessageBox.Show("Deseja Sair do Sistema?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (sair == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        public void LiberarAcesso()
        {
            menuStrip1.Enabled = true;

            if(SessaoUsuario.Cargo == "Administrador")
            {
                usuáriosToolStripMenuItem.Enabled = true;
                verFaturamentoToolStripMenuItem.Enabled = true;
                realizarVendaToolStripMenuItem1.Enabled = false;
                clientesToolStripMenuItem.Enabled = true;
                produtosToolStripMenuItem.Enabled = true;
                categoriasToolStripMenuItem.Enabled = true;
            }
            else if(SessaoUsuario.Cargo == "Financeiro")
            {
                usuáriosToolStripMenuItem.Enabled = false;
                verFaturamentoToolStripMenuItem.Enabled = true;
                realizarVendaToolStripMenuItem1.Enabled = false; 
                clientesToolStripMenuItem.Enabled = false;
                produtosToolStripMenuItem.Enabled = false;
                categoriasToolStripMenuItem.Enabled = false;
            }
            else
            {
                usuáriosToolStripMenuItem.Enabled = false;
                verFaturamentoToolStripMenuItem.Enabled = false;
                realizarVendaToolStripMenuItem1.Enabled = true;
                clientesToolStripMenuItem.Enabled = true;
                produtosToolStripMenuItem.Enabled = true;
                categoriasToolStripMenuItem.Enabled = true;
            }

            toolStripStatusLabel1.Text = $"Usuário: {SessaoUsuario.Nome} ({SessaoUsuario.Cargo})";
        }
    }
}
