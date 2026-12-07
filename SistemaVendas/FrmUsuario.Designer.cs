namespace SistemaVendas
{
    partial class FrmUsuario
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
            btnCancelar = new Button();
            btnFechar = new Button();
            btnExcluir = new Button();
            btnAlterar = new Button();
            btnSalvar = new Button();
            btnNovo = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtCodigoUsuario = new TextBox();
            txtNomeUsuario = new TextBox();
            txtProntuarioUsuario = new TextBox();
            txtSenhaUsuario = new TextBox();
            cbStatusUsuario = new ComboBox();
            mtxtCpfUsuario = new MaskedTextBox();
            label8 = new Label();
            cmbCargo = new ComboBox();
            dtgUsuario = new DataGridView();
            Codigo = new DataGridViewTextBoxColumn();
            Nome = new DataGridViewTextBoxColumn();
            Prontuario = new DataGridViewTextBoxColumn();
            CPF = new DataGridViewTextBoxColumn();
            Cargo = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dtgUsuario).BeginInit();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(203, 319);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 31);
            btnCancelar.TabIndex = 44;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(203, 35);
            btnFechar.Margin = new Padding(3, 4, 3, 4);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(86, 31);
            btnFechar.TabIndex = 43;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(111, 319);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(86, 31);
            btnExcluir.TabIndex = 42;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(18, 319);
            btnAlterar.Margin = new Padding(3, 4, 3, 4);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(86, 31);
            btnAlterar.TabIndex = 41;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(111, 35);
            btnSalvar.Margin = new Padding(3, 4, 3, 4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(86, 31);
            btnSalvar.TabIndex = 39;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(19, 35);
            btnNovo.Margin = new Padding(3, 4, 3, 4);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(86, 31);
            btnNovo.TabIndex = 38;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 81);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 45;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 116);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 46;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 151);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 47;
            label3.Text = "Prontuário:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(72, 186);
            label5.Name = "label5";
            label5.Size = new Size(36, 20);
            label5.TabIndex = 49;
            label5.Text = "CPF:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(57, 221);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 50;
            label6.Text = "Senha:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(56, 257);
            label7.Name = "label7";
            label7.Size = new Size(52, 20);
            label7.TabIndex = 51;
            label7.Text = "Status:";
            // 
            // txtCodigoUsuario
            // 
            txtCodigoUsuario.Location = new Point(111, 74);
            txtCodigoUsuario.Margin = new Padding(3, 4, 3, 4);
            txtCodigoUsuario.Name = "txtCodigoUsuario";
            txtCodigoUsuario.Size = new Size(114, 27);
            txtCodigoUsuario.TabIndex = 52;
            txtCodigoUsuario.TextChanged += CamposFiltro_Changed;
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.Location = new Point(111, 109);
            txtNomeUsuario.Margin = new Padding(3, 4, 3, 4);
            txtNomeUsuario.Name = "txtNomeUsuario";
            txtNomeUsuario.Size = new Size(130, 27);
            txtNomeUsuario.TabIndex = 53;
            txtNomeUsuario.TextChanged += CamposFiltro_Changed;
            // 
            // txtProntuarioUsuario
            // 
            txtProntuarioUsuario.Location = new Point(111, 144);
            txtProntuarioUsuario.Margin = new Padding(3, 4, 3, 4);
            txtProntuarioUsuario.Name = "txtProntuarioUsuario";
            txtProntuarioUsuario.Size = new Size(114, 27);
            txtProntuarioUsuario.TabIndex = 54;
            txtProntuarioUsuario.TextChanged += CamposFiltro_Changed;
            // 
            // txtSenhaUsuario
            // 
            txtSenhaUsuario.Location = new Point(111, 214);
            txtSenhaUsuario.Margin = new Padding(3, 4, 3, 4);
            txtSenhaUsuario.Name = "txtSenhaUsuario";
            txtSenhaUsuario.PasswordChar = '*';
            txtSenhaUsuario.Size = new Size(114, 27);
            txtSenhaUsuario.TabIndex = 57;
            // 
            // cbStatusUsuario
            // 
            cbStatusUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatusUsuario.FormattingEnabled = true;
            cbStatusUsuario.Location = new Point(111, 249);
            cbStatusUsuario.Margin = new Padding(3, 4, 3, 4);
            cbStatusUsuario.Name = "cbStatusUsuario";
            cbStatusUsuario.Size = new Size(138, 28);
            cbStatusUsuario.TabIndex = 58;
            cbStatusUsuario.SelectedIndexChanged += CamposFiltro_Changed;
            // 
            // mtxtCpfUsuario
            // 
            mtxtCpfUsuario.Location = new Point(111, 179);
            mtxtCpfUsuario.Margin = new Padding(3, 4, 3, 4);
            mtxtCpfUsuario.Mask = "000,000,000-00";
            mtxtCpfUsuario.Name = "mtxtCpfUsuario";
            mtxtCpfUsuario.Size = new Size(124, 27);
            mtxtCpfUsuario.TabIndex = 59;
            mtxtCpfUsuario.TextChanged += CamposFiltro_Changed;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(57, 292);
            label8.Name = "label8";
            label8.Size = new Size(52, 20);
            label8.TabIndex = 60;
            label8.Text = "Cargo:";
            // 
            // cmbCargo
            // 
            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Location = new Point(111, 284);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(138, 28);
            cmbCargo.TabIndex = 61;
            cmbCargo.SelectedIndexChanged += CamposFiltro_Changed;
            // 
            // dtgUsuario
            // 
            dtgUsuario.AllowUserToAddRows = false;
            dtgUsuario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgUsuario.Columns.AddRange(new DataGridViewColumn[] { Codigo, Nome, Prontuario, CPF, Cargo, Status });
            dtgUsuario.Location = new Point(301, 35);
            dtgUsuario.Name = "dtgUsuario";
            dtgUsuario.ReadOnly = true;
            dtgUsuario.RowHeadersWidth = 51;
            dtgUsuario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgUsuario.Size = new Size(803, 315);
            dtgUsuario.TabIndex = 62;
            dtgUsuario.CellClick += dtgUsuario_CellClick;
            // 
            // Codigo
            // 
            Codigo.DataPropertyName = "idUsuario";
            Codigo.HeaderText = "Codigo";
            Codigo.MinimumWidth = 6;
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            Codigo.Width = 125;
            // 
            // Nome
            // 
            Nome.DataPropertyName = "nome";
            Nome.HeaderText = "Nome";
            Nome.MinimumWidth = 6;
            Nome.Name = "Nome";
            Nome.ReadOnly = true;
            Nome.Width = 125;
            // 
            // Prontuario
            // 
            Prontuario.DataPropertyName = "prontuario";
            Prontuario.HeaderText = "Prontuario";
            Prontuario.MinimumWidth = 6;
            Prontuario.Name = "Prontuario";
            Prontuario.ReadOnly = true;
            Prontuario.Width = 125;
            // 
            // CPF
            // 
            CPF.DataPropertyName = "cpf";
            CPF.HeaderText = "CPF";
            CPF.MinimumWidth = 6;
            CPF.Name = "CPF";
            CPF.ReadOnly = true;
            CPF.Width = 125;
            // 
            // Cargo
            // 
            Cargo.DataPropertyName = "cargo";
            Cargo.HeaderText = "Cargo";
            Cargo.MinimumWidth = 6;
            Cargo.Name = "Cargo";
            Cargo.ReadOnly = true;
            Cargo.Width = 125;
            // 
            // Status
            // 
            Status.DataPropertyName = "statusUsuario";
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            Status.Width = 125;
            // 
            // FrmUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 382);
            Controls.Add(dtgUsuario);
            Controls.Add(cmbCargo);
            Controls.Add(label8);
            Controls.Add(mtxtCpfUsuario);
            Controls.Add(cbStatusUsuario);
            Controls.Add(txtSenhaUsuario);
            Controls.Add(txtProntuarioUsuario);
            Controls.Add(txtNomeUsuario);
            Controls.Add(txtCodigoUsuario);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnFechar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnSalvar);
            Controls.Add(btnNovo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUsuario";
            Load += FrmUsuario_Load;
            Shown += FrmUsuario_Shown;
            ((System.ComponentModel.ISupportInitialize)dtgUsuario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Button btnFechar;
        private Button btnExcluir;
        private Button btnAlterar;
        private Button btnSalvar;
        private Button btnNovo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtCodigoUsuario;
        private TextBox txtNomeUsuario;
        private TextBox txtProntuarioUsuario;
        private TextBox txtSenhaUsuario;
        private ComboBox cbStatusUsuario;
        private MaskedTextBox mtxtCpfUsuario;
        private Label label8;
        private ComboBox cmbCargo;
        private DataGridView dtgUsuario;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn Prontuario;
        private DataGridViewTextBoxColumn CPF;
        private DataGridViewTextBoxColumn Cargo;
        private DataGridViewTextBoxColumn Status;
    }
}