namespace SistemaVendas
{
    partial class FrmProduto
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCodigoProduto = new TextBox();
            txtNomeProduto = new TextBox();
            cmbCategoria = new ComboBox();
            btnNovo = new Button();
            btnSalvar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            btnFechar = new Button();
            btnCancelar = new Button();
            dtgProduto = new DataGridView();
            IdProduto = new DataGridViewTextBoxColumn();
            Nome = new DataGridViewTextBoxColumn();
            Preco = new DataGridViewTextBoxColumn();
            NomeCategoria = new DataGridViewTextBoxColumn();
            IdCategoria = new DataGridViewTextBoxColumn();
            txtPreco = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dtgProduto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 63);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 98);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 1;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 132);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 2;
            label3.Text = "Preço:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 167);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 3;
            label4.Text = "Categoria:";
            // 
            // txtCodigoProduto
            // 
            txtCodigoProduto.Location = new Point(91, 56);
            txtCodigoProduto.Margin = new Padding(3, 4, 3, 4);
            txtCodigoProduto.MaxLength = 50;
            txtCodigoProduto.Name = "txtCodigoProduto";
            txtCodigoProduto.Size = new Size(177, 27);
            txtCodigoProduto.TabIndex = 4;
            txtCodigoProduto.TextChanged += txtCodigoProduto_TextChanged;
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(92, 91);
            txtNomeProduto.Margin = new Padding(3, 4, 3, 4);
            txtNomeProduto.MaxLength = 70;
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(270, 27);
            txtNomeProduto.TabIndex = 5;
            txtNomeProduto.TextChanged += txtNomeProduto_TextChanged;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(92, 159);
            cmbCategoria.Margin = new Padding(3, 4, 3, 4);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(177, 28);
            cmbCategoria.TabIndex = 7;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(12, 15);
            btnNovo.Margin = new Padding(3, 4, 3, 4);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(122, 31);
            btnNovo.TabIndex = 8;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(147, 15);
            btnSalvar.Margin = new Padding(3, 4, 3, 4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(122, 31);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(12, 370);
            btnAlterar.Margin = new Padding(3, 4, 3, 4);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(122, 31);
            btnAlterar.TabIndex = 11;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(147, 370);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(122, 31);
            btnExcluir.TabIndex = 12;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(284, 15);
            btnFechar.Margin = new Padding(3, 4, 3, 4);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(122, 31);
            btnFechar.TabIndex = 13;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(284, 370);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(122, 31);
            btnCancelar.TabIndex = 37;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dtgProduto
            // 
            dtgProduto.AllowUserToAddRows = false;
            dtgProduto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgProduto.Columns.AddRange(new DataGridViewColumn[] { IdProduto, Nome, Preco, NomeCategoria, IdCategoria });
            dtgProduto.Location = new Point(12, 208);
            dtgProduto.MultiSelect = false;
            dtgProduto.Name = "dtgProduto";
            dtgProduto.ReadOnly = true;
            dtgProduto.RowHeadersWidth = 51;
            dtgProduto.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgProduto.Size = new Size(554, 145);
            dtgProduto.TabIndex = 39;
            dtgProduto.CellClick += dtgProduto_CellClick;
            dtgProduto.CellEnter += dtgProduto_CellClick;
            // 
            // IdProduto
            // 
            IdProduto.DataPropertyName = "IdProduto";
            IdProduto.HeaderText = "Codigo";
            IdProduto.MinimumWidth = 6;
            IdProduto.Name = "IdProduto";
            IdProduto.ReadOnly = true;
            IdProduto.Width = 125;
            // 
            // Nome
            // 
            Nome.DataPropertyName = "Nome";
            Nome.HeaderText = "Nome";
            Nome.MinimumWidth = 6;
            Nome.Name = "Nome";
            Nome.ReadOnly = true;
            Nome.Width = 125;
            // 
            // Preco
            // 
            Preco.DataPropertyName = "Preco";
            dataGridViewCellStyle1.Format = "C2";
            Preco.DefaultCellStyle = dataGridViewCellStyle1;
            Preco.HeaderText = "Preço";
            Preco.MinimumWidth = 6;
            Preco.Name = "Preco";
            Preco.ReadOnly = true;
            Preco.Width = 125;
            // 
            // NomeCategoria
            // 
            NomeCategoria.DataPropertyName = "NomeCategoria";
            NomeCategoria.HeaderText = "Categoria";
            NomeCategoria.MinimumWidth = 6;
            NomeCategoria.Name = "NomeCategoria";
            NomeCategoria.ReadOnly = true;
            NomeCategoria.Width = 125;
            // 
            // IdCategoria
            // 
            IdCategoria.DataPropertyName = "IdCategoria";
            IdCategoria.HeaderText = "IdCategoria";
            IdCategoria.MinimumWidth = 6;
            IdCategoria.Name = "IdCategoria";
            IdCategoria.ReadOnly = true;
            IdCategoria.Visible = false;
            IdCategoria.Width = 125;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(91, 125);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(100, 27);
            txtPreco.TabIndex = 40;
            txtPreco.TextAlign = HorizontalAlignment.Right;
            txtPreco.TextChanged += txtPreco_TextChanged;
            txtPreco.KeyPress += txtPreco_KeyPress;
            // 
            // FrmProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(585, 418);
            Controls.Add(txtPreco);
            Controls.Add(dtgProduto);
            Controls.Add(btnCancelar);
            Controls.Add(btnFechar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnSalvar);
            Controls.Add(btnNovo);
            Controls.Add(cmbCategoria);
            Controls.Add(txtNomeProduto);
            Controls.Add(txtCodigoProduto);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmProduto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Produtos";
            Load += FrmProduto_Load;
            Shown += FrmProduto_Shown;
            ((System.ComponentModel.ISupportInitialize)dtgProduto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCodigoProduto;
        private TextBox txtNomeProduto;
        private ComboBox cmbCategoria;
        private Button btnNovo;
        private Button btnSalvar;
        private Button btnAlterar;
        private Button btnExcluir;
        private Button btnFechar;
        private Button btnCancelar;
        private DataGridView dtgProduto;
        private TextBox txtPreco;
        private DataGridViewTextBoxColumn IdProduto;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn Preco;
        private DataGridViewTextBoxColumn NomeCategoria;
        private DataGridViewTextBoxColumn IdCategoria;
    }
}