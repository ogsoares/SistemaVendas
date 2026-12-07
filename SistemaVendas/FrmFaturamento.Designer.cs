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
            dtpDataInicio = new DateTimePicker();
            dtpDataFim = new DateTimePicker();
            btnFiltrar = new Button();
            btnLimparFiltro = new Button();
            dtgVendas = new DataGridView();
            dtgItensVenda = new DataGridView();
            lblQtdVendas = new Label();
            lblFaturamentoTotal = new Label();
            btnExportarCsv = new Button();
            btnFechar = new Button();
            label1 = new Label();
            label2 = new Label();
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
            dtgVendas.Location = new Point(32, 69);
            dtgVendas.Name = "dtgVendas";
            dtgVendas.ReadOnly = true;
            dtgVendas.RowHeadersWidth = 51;
            dtgVendas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgVendas.Size = new Size(782, 188);
            dtgVendas.TabIndex = 4;
            dtgVendas.CellClick += dtgVendas_CellClick;
            // 
            // dtgItensVenda
            // 
            dtgItensVenda.AllowUserToAddRows = false;
            dtgItensVenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgItensVenda.Location = new Point(32, 278);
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
    }
}