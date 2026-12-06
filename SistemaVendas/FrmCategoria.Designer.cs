namespace SistemaVendas
{
    partial class FrmCategoria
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            txtCodigoCategoria = new TextBox();
            txtNomeCategoria = new TextBox();
            btnFechar = new Button();
            btnExcluir = new Button();
            btnAlterar = new Button();
            btnConsultar = new Button();
            btnSalvar = new Button();
            btnNovo = new Button();
            btnCancelar = new Button();
            dtgCategoria = new DataGridView();
            idCategoriaDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nomeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoriaBindingSource = new BindingSource(components);
            label3 = new Label();
            txtPesquisaCategoria = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dtgCategoria).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoriaBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 114);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(69, 150);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 1;
            label2.Text = "Nome:";
            // 
            // txtCodigoCategoria
            // 
            txtCodigoCategoria.Location = new Point(128, 111);
            txtCodigoCategoria.Margin = new Padding(3, 4, 3, 4);
            txtCodigoCategoria.MaxLength = 50;
            txtCodigoCategoria.Name = "txtCodigoCategoria";
            txtCodigoCategoria.Size = new Size(110, 27);
            txtCodigoCategoria.TabIndex = 2;
            // 
            // txtNomeCategoria
            // 
            txtNomeCategoria.Location = new Point(128, 147);
            txtNomeCategoria.Margin = new Padding(3, 4, 3, 4);
            txtNomeCategoria.MaxLength = 70;
            txtNomeCategoria.Name = "txtNomeCategoria";
            txtNomeCategoria.Size = new Size(183, 27);
            txtNomeCategoria.TabIndex = 3;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(200, 16);
            btnFechar.Margin = new Padding(3, 4, 3, 4);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(86, 31);
            btnFechar.TabIndex = 19;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(107, 461);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(86, 31);
            btnExcluir.TabIndex = 18;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(15, 461);
            btnAlterar.Margin = new Padding(3, 4, 3, 4);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(86, 31);
            btnAlterar.TabIndex = 17;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(107, 16);
            btnConsultar.Margin = new Padding(3, 4, 3, 4);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(86, 31);
            btnConsultar.TabIndex = 16;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(200, 461);
            btnSalvar.Margin = new Padding(3, 4, 3, 4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(86, 31);
            btnSalvar.TabIndex = 15;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(15, 16);
            btnNovo.Margin = new Padding(3, 4, 3, 4);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(86, 31);
            btnNovo.TabIndex = 14;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(293, 461);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 31);
            btnCancelar.TabIndex = 37;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dtgCategoria
            // 
            dtgCategoria.AllowUserToAddRows = false;
            dtgCategoria.AutoGenerateColumns = false;
            dtgCategoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgCategoria.Columns.AddRange(new DataGridViewColumn[] { idCategoriaDataGridViewTextBoxColumn, nomeDataGridViewTextBoxColumn });
            dtgCategoria.DataSource = categoriaBindingSource;
            dtgCategoria.Location = new Point(57, 204);
            dtgCategoria.Margin = new Padding(3, 4, 3, 4);
            dtgCategoria.Name = "dtgCategoria";
            dtgCategoria.ReadOnly = true;
            dtgCategoria.RowHeadersWidth = 51;
            dtgCategoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgCategoria.Size = new Size(278, 229);
            dtgCategoria.TabIndex = 38;
            dtgCategoria.CellClick += dtgCategoria_CellClick;
            // 
            // idCategoriaDataGridViewTextBoxColumn
            // 
            idCategoriaDataGridViewTextBoxColumn.DataPropertyName = "IdCategoria";
            idCategoriaDataGridViewTextBoxColumn.HeaderText = "IdCategoria";
            idCategoriaDataGridViewTextBoxColumn.MinimumWidth = 6;
            idCategoriaDataGridViewTextBoxColumn.Name = "idCategoriaDataGridViewTextBoxColumn";
            idCategoriaDataGridViewTextBoxColumn.ReadOnly = true;
            idCategoriaDataGridViewTextBoxColumn.Width = 125;
            // 
            // nomeDataGridViewTextBoxColumn
            // 
            nomeDataGridViewTextBoxColumn.DataPropertyName = "Nome";
            nomeDataGridViewTextBoxColumn.HeaderText = "Nome";
            nomeDataGridViewTextBoxColumn.MinimumWidth = 6;
            nomeDataGridViewTextBoxColumn.Name = "nomeDataGridViewTextBoxColumn";
            nomeDataGridViewTextBoxColumn.ReadOnly = true;
            nomeDataGridViewTextBoxColumn.Width = 125;
            // 
            // categoriaBindingSource
            // 
            categoriaBindingSource.DataSource = typeof(Categoria);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 79);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 39;
            label3.Text = "Pesquisar:";
            // 
            // txtPesquisaCategoria
            // 
            txtPesquisaCategoria.Location = new Point(128, 72);
            txtPesquisaCategoria.Margin = new Padding(3, 4, 3, 4);
            txtPesquisaCategoria.Name = "txtPesquisaCategoria";
            txtPesquisaCategoria.PlaceholderText = "Pesquise pelo código ou nome";
            txtPesquisaCategoria.Size = new Size(206, 27);
            txtPesquisaCategoria.TabIndex = 40;
            txtPesquisaCategoria.TextChanged += txtPesquisaCategoria_TextChanged;
            // 
            // FrmCategoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 600);
            Controls.Add(txtPesquisaCategoria);
            Controls.Add(label3);
            Controls.Add(dtgCategoria);
            Controls.Add(btnCancelar);
            Controls.Add(btnFechar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnConsultar);
            Controls.Add(btnSalvar);
            Controls.Add(btnNovo);
            Controls.Add(txtNomeCategoria);
            Controls.Add(txtCodigoCategoria);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmCategoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Categorias";
            Load += FrmCategoria_Load;
            ((System.ComponentModel.ISupportInitialize)dtgCategoria).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoriaBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCodigoCategoria;
        private TextBox txtNomeCategoria;
        private Button btnFechar;
        private Button btnExcluir;
        private Button btnAlterar;
        private Button btnConsultar;
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnCancelar;
        private DataGridView dtgCategoria;
        private BindingSource categoriaBindingSource;
        private DataGridViewTextBoxColumn idCategoriaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nomeDataGridViewTextBoxColumn;
        private Label label3;
        private TextBox txtPesquisaCategoria;
    }
}