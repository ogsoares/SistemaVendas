namespace SistemaVendas
{
    partial class FrmFaturamento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dtpDataInicio = new DateTimePicker();
            dtpDataFim = new DateTimePicker();
            btnFiltrar = new Button();
            btnLimparFiltro = new Button();
            dtgVendas = new DataGridView();
            CodigoVenda = new DataGridViewTextBoxColumn();
            DataVenda = new DataGridViewTextBoxColumn();
            Cliente = new DataGridViewTextBoxColumn();
            Vendedor = new DataGridViewTextBoxColumn();
            ValorTotal = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            dtgItensVenda = new DataGridView();
            lblQtdVendas = new Label();
            lblFaturamentoTotal = new Label();
            btnExportarCsv = new Button();
            btnFechar = new Button();
            label1 = new Label();
            label2 = new Label();
            CodigoProduto = new DataGridViewTextBoxColumn();
            Produto = new DataGridViewTextBoxColumn();
            Quantidade = new DataGridViewTextBoxColumn();
            PrecoUnitario = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dtgVendas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgItensVenda).BeginInit();
            SuspendLayout();
            // 
            // dtpDataInicio
            // 
            dtpDataInicio.Format = DateTimePickerFormat.Short;
            dtpDataInicio.Location = new Point(125, 28);
            dtpDataInicio.Name = "dtpDataInicio";
            dtpDataInicio.Size = new Size(123, 27);
            dtpDataInicio.TabIndex = 0;
            // 
            // dtpDataFim
            // 
            dtpDataFim.Format = DateTimePickerFormat.Short;
            dtpDataFim.Location = new Point(357, 28);
            dtpDataFim.Name = "dtpDataFim";
            dtpDataFim.Size = new Size(123, 27);
            dtpDataFim.TabIndex = 1;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(542, 24);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(133, 29);
            btnFiltrar.TabIndex = 2;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnLimparFiltro
            // 
            btnLimparFiltro.Location = new Point(681, 24);
            btnLimparFiltro.Name = "btnLimparFiltro";
            btnLimparFiltro.Size = new Size(133, 29);
            btnLimparFiltro.TabIndex = 3;
            btnLimparFiltro.Text = "Limpar Filtro";
            btnLimparFiltro.UseVisualStyleBackColor = true;
            btnLimparFiltro.Click += btnLimparFiltro_Click;
            // 
            // dtgVendas
            // 
            dtgVendas.AllowUserToAddRows = false;
            dtgVendas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgVendas.Columns.AddRange(new DataGridViewColumn[] { CodigoVenda, DataVenda, Cliente, Vendedor, ValorTotal, Status });
            dtgVendas.Location = new Point(32, 69);
            dtgVendas.Name = "dtgVendas";
            dtgVendas.ReadOnly = true;
            dtgVendas.RowHeadersWidth = 51;
            dtgVendas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgVendas.Size = new Size(782, 188);
            dtgVendas.TabIndex = 4;
            dtgVendas.CellClick += dtgVendas_CellClick;
            // 
            // CodigoVenda
            // 
            CodigoVenda.DataPropertyName = "CodigoVenda";
            CodigoVenda.HeaderText = "Nº Venda";
            CodigoVenda.MinimumWidth = 6;
            CodigoVenda.Name = "CodigoVenda";
            CodigoVenda.ReadOnly = true;
            CodigoVenda.Width = 125;
            // 
            // DataVenda
            // 
            DataVenda.DataPropertyName = "DataVenda";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy HH:mm";
            DataVenda.DefaultCellStyle = dataGridViewCellStyle1;
            DataVenda.HeaderText = "Data / Hora";
            DataVenda.MinimumWidth = 6;
            DataVenda.Name = "DataVenda";
            DataVenda.ReadOnly = true;
            DataVenda.Width = 125;
            // 
            // Cliente
            // 
            Cliente.DataPropertyName = "Cliente";
            Cliente.HeaderText = "Cliente";
            Cliente.MinimumWidth = 6;
            Cliente.Name = "Cliente";
            Cliente.ReadOnly = true;
            Cliente.Width = 125;
            // 
            // Vendedor
            // 
            Vendedor.DataPropertyName = "Vendedor";
            Vendedor.HeaderText = "Vendedor";
            Vendedor.MinimumWidth = 6;
            Vendedor.Name = "Vendedor";
            Vendedor.ReadOnly = true;
            Vendedor.Width = 125;
            // 
            // ValorTotal
            // 
            ValorTotal.DataPropertyName = "ValorTotal";
            dataGridViewCellStyle2.Format = "C2";
            ValorTotal.DefaultCellStyle = dataGridViewCellStyle2;
            ValorTotal.HeaderText = "Valor Total";
            ValorTotal.MinimumWidth = 6;
            ValorTotal.Name = "ValorTotal";
            ValorTotal.ReadOnly = true;
            ValorTotal.Width = 125;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            Status.Width = 125;
            // 
            // dtgItensVenda
            // 
            dtgItensVenda.AllowUserToAddRows = false;
            dtgItensVenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgItensVenda.Columns.AddRange(new DataGridViewColumn[] { CodigoProduto, Produto, Quantidade, PrecoUnitario, Subtotal });
            dtgItensVenda.Location = new Point(32, 275);
            dtgItensVenda.Name = "dtgItensVenda";
            dtgItensVenda.ReadOnly = true;
            dtgItensVenda.RowHeadersWidth = 51;
            dtgItensVenda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgItensVenda.Size = new Size(782, 188);
            dtgItensVenda.TabIndex = 5;
            // 
            // lblQtdVendas
            // 
            lblQtdVendas.AutoSize = true;
            lblQtdVendas.Location = new Point(32, 493);
            lblQtdVendas.Name = "lblQtdVendas";
            lblQtdVendas.Size = new Size(135, 20);
            lblQtdVendas.TabIndex = 6;
            lblQtdVendas.Text = "Vendas no Periodo:";
            // 
            // lblFaturamentoTotal
            // 
            lblFaturamentoTotal.AutoSize = true;
            lblFaturamentoTotal.Location = new Point(272, 493);
            lblFaturamentoTotal.Name = "lblFaturamentoTotal";
            lblFaturamentoTotal.Size = new Size(132, 20);
            lblFaturamentoTotal.TabIndex = 7;
            lblFaturamentoTotal.Text = "Faturamento Total:";
            // 
            // btnExportarCsv
            // 
            btnExportarCsv.Location = new Point(542, 484);
            btnExportarCsv.Name = "btnExportarCsv";
            btnExportarCsv.Size = new Size(133, 29);
            btnExportarCsv.TabIndex = 8;
            btnExportarCsv.Text = "Exportar CSV";
            btnExportarCsv.UseVisualStyleBackColor = true;
            btnExportarCsv.Click += btnExportarCsv_Click;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(681, 484);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(133, 29);
            btnFechar.TabIndex = 9;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 33);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 10;
            label1.Text = "Data Inicial:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(272, 33);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 11;
            label2.Text = "Data Final:";
            // 
            // CodigoProduto
            // 
            CodigoProduto.DataPropertyName = "CodigoProduto";
            CodigoProduto.HeaderText = "Cód.";
            CodigoProduto.MinimumWidth = 6;
            CodigoProduto.Name = "CodigoProduto";
            CodigoProduto.ReadOnly = true;
            CodigoProduto.Width = 125;
            // 
            // Produto
            // 
            Produto.DataPropertyName = "Produto";
            Produto.HeaderText = "Produto";
            Produto.MinimumWidth = 6;
            Produto.Name = "Produto";
            Produto.ReadOnly = true;
            Produto.Width = 250;
            // 
            // Quantidade
            // 
            Quantidade.DataPropertyName = "Quantidade";
            Quantidade.HeaderText = "Qtd";
            Quantidade.MinimumWidth = 6;
            Quantidade.Name = "Quantidade";
            Quantidade.ReadOnly = true;
            Quantidade.Width = 125;
            // 
            // PrecoUnitario
            // 
            PrecoUnitario.DataPropertyName = "PrecoUnitario";
            dataGridViewCellStyle3.Format = "C2";
            PrecoUnitario.DefaultCellStyle = dataGridViewCellStyle3;
            PrecoUnitario.HeaderText = "Preço Unit.";
            PrecoUnitario.MinimumWidth = 6;
            PrecoUnitario.Name = "PrecoUnitario";
            PrecoUnitario.ReadOnly = true;
            PrecoUnitario.Width = 125;
            // 
            // Subtotal
            // 
            Subtotal.DataPropertyName = "Subtotal";
            dataGridViewCellStyle4.Format = "C2";
            Subtotal.DefaultCellStyle = dataGridViewCellStyle4;
            Subtotal.HeaderText = "Subtotal";
            Subtotal.MinimumWidth = 6;
            Subtotal.Name = "Subtotal";
            Subtotal.ReadOnly = true;
            Subtotal.Width = 125;
            // 
            // FrmFaturamento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(853, 537);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnFechar);
            Controls.Add(btnExportarCsv);
            Controls.Add(lblFaturamentoTotal);
            Controls.Add(lblQtdVendas);
            Controls.Add(dtgItensVenda);
            Controls.Add(dtgVendas);
            Controls.Add(btnLimparFiltro);
            Controls.Add(btnFiltrar);
            Controls.Add(dtpDataFim);
            Controls.Add(dtpDataInicio);
            ImeMode = ImeMode.Off;
            Name = "FrmFaturamento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmFaturamento";
            Load += FrmFaturamento_Load;
            ((System.ComponentModel.ISupportInitialize)dtgVendas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgItensVenda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpDataInicio;
        private DateTimePicker dtpDataFim;
        private Button btnFiltrar;
        private Button btnLimparFiltro;
        private DataGridView dtgVendas;
        private DataGridView dtgItensVenda;
        private Label lblQtdVendas;
        private Label lblFaturamentoTotal;
        private Button btnExportarCsv;
        private Button btnFechar;
        private Label label1;
        private Label label2;
        private DataGridViewTextBoxColumn CodigoVenda;
        private DataGridViewTextBoxColumn DataVenda;
        private DataGridViewTextBoxColumn Cliente;
        private DataGridViewTextBoxColumn Vendedor;
        private DataGridViewTextBoxColumn ValorTotal;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn CodigoProduto;
        private DataGridViewTextBoxColumn Produto;
        private DataGridViewTextBoxColumn Quantidade;
        private DataGridViewTextBoxColumn PrecoUnitario;
        private DataGridViewTextBoxColumn Subtotal;
    }
}