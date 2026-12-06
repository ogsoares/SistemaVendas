namespace SistemaVendas
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            sistemaDeVendasToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            categoriasToolStripMenuItem = new ToolStripMenuItem();
            usuáriosToolStripMenuItem = new ToolStripMenuItem();
            vendasToolStripMenuItem1 = new ToolStripMenuItem();
            realizarVendaToolStripMenuItem1 = new ToolStripMenuItem();
            verFaturamentoToolStripMenuItem = new ToolStripMenuItem();
            janelasToolStripMenuItem1 = new ToolStripMenuItem();
            organizarToolStripMenuItem1 = new ToolStripMenuItem();
            horizontalToolStripMenuItem1 = new ToolStripMenuItem();
            verticalToolStripMenuItem1 = new ToolStripMenuItem();
            cascataToolStripMenuItem1 = new ToolStripMenuItem();
            fecharTodasToolStripMenuItem1 = new ToolStripMenuItem();
            sistemaToolStripMenuItem1 = new ToolStripMenuItem();
            sobreToolStripMenuItem1 = new ToolStripMenuItem();
            sairToolStripMenuItem1 = new ToolStripMenuItem();
            desconectarEFecharToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { sistemaDeVendasToolStripMenuItem, vendasToolStripMenuItem1, janelasToolStripMenuItem1, sistemaToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // sistemaDeVendasToolStripMenuItem
            // 
            sistemaDeVendasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clientesToolStripMenuItem, produtosToolStripMenuItem, categoriasToolStripMenuItem, usuáriosToolStripMenuItem });
            sistemaDeVendasToolStripMenuItem.Name = "sistemaDeVendasToolStripMenuItem";
            sistemaDeVendasToolStripMenuItem.Size = new Size(71, 20);
            sistemaDeVendasToolStripMenuItem.Text = "Cadastros";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(130, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            // 
            // produtosToolStripMenuItem
            // 
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(130, 22);
            produtosToolStripMenuItem.Text = "Produtos";
            produtosToolStripMenuItem.Click += produtosToolStripMenuItem_Click;
            // 
            // categoriasToolStripMenuItem
            // 
            categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            categoriasToolStripMenuItem.Size = new Size(130, 22);
            categoriasToolStripMenuItem.Text = "Categorias";
            categoriasToolStripMenuItem.Click += categoriasToolStripMenuItem_Click;
            // 
            // usuáriosToolStripMenuItem
            // 
            usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            usuáriosToolStripMenuItem.Size = new Size(130, 22);
            usuáriosToolStripMenuItem.Text = "Usuários";
            usuáriosToolStripMenuItem.Click += usuáriosToolStripMenuItem_Click;
            // 
            // vendasToolStripMenuItem1
            // 
            vendasToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { realizarVendaToolStripMenuItem1, verFaturamentoToolStripMenuItem });
            vendasToolStripMenuItem1.Name = "vendasToolStripMenuItem1";
            vendasToolStripMenuItem1.Size = new Size(56, 20);
            vendasToolStripMenuItem1.Text = "Vendas";
            // 
            // realizarVendaToolStripMenuItem1
            // 
            realizarVendaToolStripMenuItem1.Name = "realizarVendaToolStripMenuItem1";
            realizarVendaToolStripMenuItem1.Size = new Size(161, 22);
            realizarVendaToolStripMenuItem1.Text = "Realizar Venda";
            realizarVendaToolStripMenuItem1.Click += realizarVendaToolStripMenuItem1_Click;
            // 
            // verFaturamentoToolStripMenuItem
            // 
            verFaturamentoToolStripMenuItem.Name = "verFaturamentoToolStripMenuItem";
            verFaturamentoToolStripMenuItem.Size = new Size(161, 22);
            verFaturamentoToolStripMenuItem.Text = "Ver Faturamento";
            verFaturamentoToolStripMenuItem.Click += verFaturamentoToolStripMenuItem_Click;
            // 
            // janelasToolStripMenuItem1
            // 
            janelasToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { organizarToolStripMenuItem1, fecharTodasToolStripMenuItem1 });
            janelasToolStripMenuItem1.Name = "janelasToolStripMenuItem1";
            janelasToolStripMenuItem1.Size = new Size(56, 20);
            janelasToolStripMenuItem1.Text = "Janelas";
            // 
            // organizarToolStripMenuItem1
            // 
            organizarToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { horizontalToolStripMenuItem1, verticalToolStripMenuItem1, cascataToolStripMenuItem1 });
            organizarToolStripMenuItem1.Name = "organizarToolStripMenuItem1";
            organizarToolStripMenuItem1.Size = new Size(143, 22);
            organizarToolStripMenuItem1.Text = "Organizar";
            // 
            // horizontalToolStripMenuItem1
            // 
            horizontalToolStripMenuItem1.Name = "horizontalToolStripMenuItem1";
            horizontalToolStripMenuItem1.Size = new Size(129, 22);
            horizontalToolStripMenuItem1.Text = "Horizontal";
            horizontalToolStripMenuItem1.Click += horizontalToolStripMenuItem1_Click;
            // 
            // verticalToolStripMenuItem1
            // 
            verticalToolStripMenuItem1.Name = "verticalToolStripMenuItem1";
            verticalToolStripMenuItem1.Size = new Size(129, 22);
            verticalToolStripMenuItem1.Text = "Vertical";
            verticalToolStripMenuItem1.Click += verticalToolStripMenuItem1_Click;
            // 
            // cascataToolStripMenuItem1
            // 
            cascataToolStripMenuItem1.Name = "cascataToolStripMenuItem1";
            cascataToolStripMenuItem1.Size = new Size(129, 22);
            cascataToolStripMenuItem1.Text = "Cascata";
            cascataToolStripMenuItem1.Click += cascataToolStripMenuItem1_Click;
            // 
            // fecharTodasToolStripMenuItem1
            // 
            fecharTodasToolStripMenuItem1.Name = "fecharTodasToolStripMenuItem1";
            fecharTodasToolStripMenuItem1.Size = new Size(143, 22);
            fecharTodasToolStripMenuItem1.Text = "Fechar Todas";
            fecharTodasToolStripMenuItem1.Click += fecharTodasToolStripMenuItem1_Click;
            // 
            // sistemaToolStripMenuItem1
            // 
            sistemaToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { sobreToolStripMenuItem1, sairToolStripMenuItem1, desconectarEFecharToolStripMenuItem });
            sistemaToolStripMenuItem1.Name = "sistemaToolStripMenuItem1";
            sistemaToolStripMenuItem1.Size = new Size(60, 20);
            sistemaToolStripMenuItem1.Text = "Sistema";
            // 
            // sobreToolStripMenuItem1
            // 
            sobreToolStripMenuItem1.Name = "sobreToolStripMenuItem1";
            sobreToolStripMenuItem1.Size = new Size(139, 22);
            sobreToolStripMenuItem1.Text = "Sobre";
            sobreToolStripMenuItem1.Click += sobreToolStripMenuItem1_Click;
            // 
            // sairToolStripMenuItem1
            // 
            sairToolStripMenuItem1.Name = "sairToolStripMenuItem1";
            sairToolStripMenuItem1.Size = new Size(139, 22);
            sairToolStripMenuItem1.Text = "Desconectar";
            sairToolStripMenuItem1.Click += sairToolStripMenuItem1_Click;
            // 
            // desconectarEFecharToolStripMenuItem
            // 
            desconectarEFecharToolStripMenuItem.Name = "desconectarEFecharToolStripMenuItem";
            desconectarEFecharToolStripMenuItem.Size = new Size(139, 22);
            desconectarEFecharToolStripMenuItem.Text = "Sair";
            desconectarEFecharToolStripMenuItem.Click += desconectarEFecharToolStripMenuItem_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            Name = "FrmPrincipal";
            Text = "Sistema de Vendas";
            WindowState = FormWindowState.Maximized;
            Load += FrmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStripMenuItem sistemaDeVendasToolStripMenuItem;
        private ToolStripMenuItem vendasToolStripMenuItem1;
        private ToolStripMenuItem janelasToolStripMenuItem1;
        private ToolStripMenuItem sistemaToolStripMenuItem1;
        private ToolStripMenuItem realizarVendaToolStripMenuItem1;
        private ToolStripMenuItem organizarToolStripMenuItem1;
        private ToolStripMenuItem horizontalToolStripMenuItem1;
        private ToolStripMenuItem verticalToolStripMenuItem1;
        private ToolStripMenuItem cascataToolStripMenuItem1;
        private ToolStripMenuItem fecharTodasToolStripMenuItem1;
        private ToolStripMenuItem sobreToolStripMenuItem1;
        private ToolStripMenuItem sairToolStripMenuItem1;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem;
        private ToolStripMenuItem categoriasToolStripMenuItem;
        private ToolStripMenuItem usuáriosToolStripMenuItem;
        private ToolStripMenuItem verFaturamentoToolStripMenuItem;
        private ToolStripMenuItem desconectarEFecharToolStripMenuItem;
        public MenuStrip menuStrip1;
    }
}
