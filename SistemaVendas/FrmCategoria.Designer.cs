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
            btnSalvar = new Button();
            btnNovo = new Button();
            btnCancelar = new Button();
            dtgCategoria = new DataGridView();
            categoriaBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dtgCategoria).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoriaBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 60);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 96);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 1;
            label2.Text = "Nome:";
            // 
            // txtCodigoCategoria
            // 
            txtCodigoCategoria.Location = new Point(101, 57);
            txtCodigoCategoria.Margin = new Padding(3, 4, 3, 4);
            txtCodigoCategoria.MaxLength = 50;
            txtCodigoCategoria.Name = "txtCodigoCategoria";
            txtCodigoCategoria.Size = new Size(124, 27);
            txtCodigoCategoria.TabIndex = 2;
            txtCodigoCategoria.TextChanged += txtCodigoCategoria_TextChanged;
            // 
            // txtNomeCategoria
            // 
            txtNomeCategoria.Location = new Point(101, 93);
            txtNomeCategoria.Margin = new Padding(3, 4, 3, 4);
            txtNomeCategoria.MaxLength = 70;
            txtNomeCategoria.Name = "txtNomeCategoria";
            txtNomeCategoria.Size = new Size(191, 27);
            txtNomeCategoria.TabIndex = 3;
            txtNomeCategoria.TextChanged += txtNomeCategoria_TextChanged;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(222, 18);
            btnFechar.Margin = new Padding(3, 4, 3, 4);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(94, 31);
            btnFechar.TabIndex = 19;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(122, 364);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(94, 31);
            btnExcluir.TabIndex = 18;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(22, 364);
            btnAlterar.Margin = new Padding(3, 4, 3, 4);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(94, 31);
            btnAlterar.TabIndex = 17;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(122, 18);
            btnSalvar.Margin = new Padding(3, 4, 3, 4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(94, 31);
            btnSalvar.TabIndex = 15;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(22, 18);
            btnNovo.Margin = new Padding(3, 4, 3, 4);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(94, 31);
            btnNovo.TabIndex = 14;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(222, 364);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 31);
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
            dtgCategoria.DataSource = categoriaBindingSource;
            dtgCategoria.Location = new Point(22, 127);
            dtgCategoria.Margin = new Padding(3, 4, 3, 4);
            dtgCategoria.Name = "dtgCategoria";
            dtgCategoria.ReadOnly = true;
            dtgCategoria.RowHeadersWidth = 51;
            dtgCategoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgCategoria.Size = new Size(294, 229);
            dtgCategoria.TabIndex = 38;
            dtgCategoria.CellClick += dtgCategoria_CellClick;
            // 
            // FrmCategoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 403);
            Controls.Add(dtgCategoria);
            Controls.Add(btnCancelar);
            Controls.Add(btnFechar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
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
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnCancelar;
        private DataGridView dtgCategoria;
        private BindingSource categoriaBindingSource;
        private DataGridViewTextBoxColumn idCategoriaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nomeDataGridViewTextBoxColumn;
    }
}