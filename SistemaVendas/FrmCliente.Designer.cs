namespace SistemaVendas
{
    partial class FrmCliente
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
            txtCodigoCliente = new TextBox();
            txtNumero = new TextBox();
            txtNomeCliente = new TextBox();
            txtBairro = new TextBox();
            txtRua = new TextBox();
            txtCidade = new TextBox();
            txtComplemento = new TextBox();
            cmbRG = new ComboBox();
            cmbUF = new ComboBox();
            cmbStatusCliente = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            btnFechar = new Button();
            btnExcluir = new Button();
            btnAlterar = new Button();
            btnSalvar = new Button();
            btnNovo = new Button();
            btnCancelar = new Button();
            mtxtCEP = new MaskedTextBox();
            mtxtTelefone = new MaskedTextBox();
            mtxtRgCliente = new MaskedTextBox();
            mtxtCpfCliente = new MaskedTextBox();
            dtgCliente = new DataGridView();
            Codigo = new DataGridViewTextBoxColumn();
            Nome = new DataGridViewTextBoxColumn();
            CPF = new DataGridViewTextBoxColumn();
            Telefone = new DataGridViewTextBoxColumn();
            Credito = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            txtCredito = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dtgCliente).BeginInit();
            SuspendLayout();
            // 
            // txtCodigoCliente
            // 
            txtCodigoCliente.Location = new Point(85, 63);
            txtCodigoCliente.Margin = new Padding(3, 4, 3, 4);
            txtCodigoCliente.MaxLength = 50;
            txtCodigoCliente.Name = "txtCodigoCliente";
            txtCodigoCliente.Size = new Size(178, 27);
            txtCodigoCliente.TabIndex = 0;
            txtCodigoCliente.TextChanged += CamposFiltro_Changed;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(122, 257);
            txtNumero.Margin = new Padding(3, 4, 3, 4);
            txtNumero.MaxLength = 6;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(62, 27);
            txtNumero.TabIndex = 13;
            txtNumero.TextChanged += CamposFiltro_Changed;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(85, 99);
            txtNomeCliente.Margin = new Padding(3, 4, 3, 4);
            txtNomeCliente.MaxLength = 70;
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(237, 27);
            txtNomeCliente.TabIndex = 1;
            txtNomeCliente.TextChanged += CamposFiltro_Changed;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(122, 292);
            txtBairro.Margin = new Padding(3, 4, 3, 4);
            txtBairro.MaxLength = 30;
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(324, 27);
            txtBairro.TabIndex = 11;
            txtBairro.TextChanged += CamposFiltro_Changed;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(122, 330);
            txtRua.Margin = new Padding(3, 4, 3, 4);
            txtRua.MaxLength = 30;
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(185, 27);
            txtRua.TabIndex = 12;
            txtRua.TextChanged += CamposFiltro_Changed;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(122, 182);
            txtCidade.Margin = new Padding(3, 4, 3, 4);
            txtCidade.MaxLength = 25;
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(185, 27);
            txtCidade.TabIndex = 9;
            txtCidade.TextChanged += CamposFiltro_Changed;
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(122, 365);
            txtComplemento.Margin = new Padding(3, 4, 3, 4);
            txtComplemento.MaxLength = 50;
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(185, 27);
            txtComplemento.TabIndex = 14;
            txtComplemento.TextChanged += CamposFiltro_Changed;
            // 
            // cmbRG
            // 
            cmbRG.FormattingEnabled = true;
            cmbRG.Items.AddRange(new object[] { "AC", "AL", "AP ", "AM ", "BA ", "CE", "DF", "ES", "GO", "MA", "MT ", "MS ", "MG", "PA ", "PB ", "PR ", "PE", "PI", "RJ ", "RN", "RS ", "RO", "RR ", "SC ", "SP", "SE", "TO" });
            cmbRG.Location = new Point(412, 212);
            cmbRG.Margin = new Padding(3, 4, 3, 4);
            cmbRG.Name = "cmbRG";
            cmbRG.Size = new Size(66, 28);
            cmbRG.TabIndex = 4;
            cmbRG.SelectedIndexChanged += CamposFiltro_Changed;
            // 
            // cmbUF
            // 
            cmbUF.FormattingEnabled = true;
            cmbUF.Items.AddRange(new object[] { "AL", "AP ", "AM ", "BA ", "CE", "DF", "ES", "GO", "MA", "MT ", "MS ", "MG", "PA ", "PB ", "PR ", "PE", "PI", "RJ ", "RN", "RS ", "RO", "RR ", "SC ", "SP", "SE", "TO" });
            cmbUF.Location = new Point(122, 221);
            cmbUF.Margin = new Padding(3, 4, 3, 4);
            cmbUF.Name = "cmbUF";
            cmbUF.Size = new Size(62, 28);
            cmbUF.TabIndex = 10;
            cmbUF.SelectedIndexChanged += CamposFiltro_Changed;
            // 
            // cmbStatusCliente
            // 
            cmbStatusCliente.FormattingEnabled = true;
            cmbStatusCliente.Location = new Point(415, 99);
            cmbStatusCliente.Margin = new Padding(3, 4, 3, 4);
            cmbStatusCliente.Name = "cmbStatusCliente";
            cmbStatusCliente.Size = new Size(116, 28);
            cmbStatusCliente.TabIndex = 7;
            cmbStatusCliente.SelectedIndexChanged += CamposFiltro_Changed;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 70);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 15;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 107);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 16;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(372, 145);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 17;
            label3.Text = "CPF:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(379, 184);
            label4.Name = "label4";
            label4.Size = new Size(31, 20);
            label4.TabIndex = 18;
            label4.Text = "RG:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(336, 220);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 19;
            label5.Text = "UF do RG:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(80, 341);
            label6.Name = "label6";
            label6.Size = new Size(37, 20);
            label6.TabIndex = 20;
            label6.Text = "Rua:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(50, 264);
            label7.Name = "label7";
            label7.Size = new Size(66, 20);
            label7.TabIndex = 21;
            label7.Text = "Número:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 375);
            label8.Name = "label8";
            label8.Size = new Size(107, 20);
            label8.TabIndex = 22;
            label8.Text = "Complemento:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(68, 302);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 23;
            label9.Text = "Bairro:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(61, 193);
            label10.Name = "label10";
            label10.Size = new Size(59, 20);
            label10.TabIndex = 24;
            label10.Text = "Cidade:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(79, 154);
            label11.Name = "label11";
            label11.Size = new Size(37, 20);
            label11.TabIndex = 25;
            label11.Text = "CEP:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(87, 232);
            label12.Name = "label12";
            label12.Size = new Size(29, 20);
            label12.TabIndex = 26;
            label12.Text = "UF:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(341, 258);
            label13.Name = "label13";
            label13.Size = new Size(69, 20);
            label13.TabIndex = 27;
            label13.Text = "Telefone:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(357, 107);
            label14.Name = "label14";
            label14.Size = new Size(52, 20);
            label14.TabIndex = 28;
            label14.Text = "Status:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(290, 70);
            label15.Name = "label15";
            label15.Size = new Size(127, 20);
            label15.TabIndex = 29;
            label15.Text = "Limite de Crédito:";
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(293, 13);
            btnFechar.Margin = new Padding(3, 4, 3, 4);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(124, 31);
            btnFechar.TabIndex = 19;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(156, 423);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(124, 31);
            btnExcluir.TabIndex = 18;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(15, 423);
            btnAlterar.Margin = new Padding(3, 4, 3, 4);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(124, 31);
            btnAlterar.TabIndex = 16;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(156, 13);
            btnSalvar.Margin = new Padding(3, 4, 3, 4);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(124, 31);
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
            btnNovo.Size = new Size(124, 31);
            btnNovo.TabIndex = 0;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(293, 423);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(124, 31);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // mtxtCEP
            // 
            mtxtCEP.Location = new Point(122, 144);
            mtxtCEP.Margin = new Padding(3, 4, 3, 4);
            mtxtCEP.Mask = "00000-000";
            mtxtCEP.Name = "mtxtCEP";
            mtxtCEP.Size = new Size(121, 27);
            mtxtCEP.TabIndex = 8;
            mtxtCEP.TextChanged += CamposFiltro_Changed;
            mtxtCEP.Leave += mtxtCEP_Leave;
            // 
            // mtxtTelefone
            // 
            mtxtTelefone.Location = new Point(412, 251);
            mtxtTelefone.Margin = new Padding(3, 4, 3, 4);
            mtxtTelefone.Mask = "(00)00000-0000";
            mtxtTelefone.Name = "mtxtTelefone";
            mtxtTelefone.Size = new Size(119, 27);
            mtxtTelefone.TabIndex = 5;
            mtxtTelefone.TextChanged += CamposFiltro_Changed;
            // 
            // mtxtRgCliente
            // 
            mtxtRgCliente.Location = new Point(412, 173);
            mtxtRgCliente.Margin = new Padding(3, 4, 3, 4);
            mtxtRgCliente.Mask = "00,000,000-0";
            mtxtRgCliente.Name = "mtxtRgCliente";
            mtxtRgCliente.Size = new Size(119, 27);
            mtxtRgCliente.TabIndex = 3;
            mtxtRgCliente.Tag = "";
            mtxtRgCliente.TextChanged += CamposFiltro_Changed;
            // 
            // mtxtCpfCliente
            // 
            mtxtCpfCliente.Location = new Point(412, 135);
            mtxtCpfCliente.Margin = new Padding(3, 4, 3, 4);
            mtxtCpfCliente.Mask = "000,000,000-00";
            mtxtCpfCliente.Name = "mtxtCpfCliente";
            mtxtCpfCliente.Size = new Size(119, 27);
            mtxtCpfCliente.TabIndex = 41;
            mtxtCpfCliente.Tag = "2";
            mtxtCpfCliente.TextChanged += CamposFiltro_Changed;
            // 
            // dtgCliente
            // 
            dtgCliente.AllowUserToAddRows = false;
            dtgCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgCliente.Columns.AddRange(new DataGridViewColumn[] { Codigo, Nome, CPF, Telefone, Credito, Status });
            dtgCliente.Location = new Point(550, 18);
            dtgCliente.Name = "dtgCliente";
            dtgCliente.ReadOnly = true;
            dtgCliente.RowHeadersWidth = 51;
            dtgCliente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgCliente.Size = new Size(673, 438);
            dtgCliente.TabIndex = 20;
            dtgCliente.CellClick += dtgCliente_CellClick;
            // 
            // Codigo
            // 
            Codigo.DataPropertyName = "idCliente";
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
            // CPF
            // 
            CPF.DataPropertyName = "cpf";
            CPF.HeaderText = "CPF";
            CPF.MinimumWidth = 6;
            CPF.Name = "CPF";
            CPF.ReadOnly = true;
            CPF.Width = 125;
            // 
            // Telefone
            // 
            Telefone.DataPropertyName = "telefone";
            Telefone.HeaderText = "Telefone";
            Telefone.MinimumWidth = 6;
            Telefone.Name = "Telefone";
            Telefone.ReadOnly = true;
            Telefone.Width = 125;
            // 
            // Credito
            // 
            Credito.DataPropertyName = "credito";
            Credito.HeaderText = "Credito";
            Credito.MinimumWidth = 6;
            Credito.Name = "Credito";
            Credito.ReadOnly = true;
            Credito.Width = 125;
            // 
            // Status
            // 
            Status.DataPropertyName = "statusCliente";
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            Status.Width = 125;
            // 
            // txtCredito
            // 
            txtCredito.Location = new Point(415, 63);
            txtCredito.Name = "txtCredito";
            txtCredito.Size = new Size(116, 27);
            txtCredito.TabIndex = 6;
            txtCredito.TextAlign = HorizontalAlignment.Right;
            txtCredito.TextChanged += txtCredito_TextChanged;
            txtCredito.KeyPress += txtCredito_KeyPress;
            // 
            // FrmCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1235, 468);
            Controls.Add(txtCredito);
            Controls.Add(dtgCliente);
            Controls.Add(mtxtCpfCliente);
            Controls.Add(mtxtRgCliente);
            Controls.Add(mtxtTelefone);
            Controls.Add(mtxtCEP);
            Controls.Add(btnCancelar);
            Controls.Add(btnFechar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnSalvar);
            Controls.Add(btnNovo);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbStatusCliente);
            Controls.Add(cmbUF);
            Controls.Add(cmbRG);
            Controls.Add(txtComplemento);
            Controls.Add(txtCidade);
            Controls.Add(txtRua);
            Controls.Add(txtBairro);
            Controls.Add(txtNomeCliente);
            Controls.Add(txtNumero);
            Controls.Add(txtCodigoCliente);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Clientes";
            Load += FrmCliente_Load;
            Shown += FrmCliente_Shown;
            ((System.ComponentModel.ISupportInitialize)dtgCliente).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCodigoCliente;
        private TextBox txtRua;
        private TextBox txtNomeCliente;
        private TextBox txtCidade;
        private TextBox txtBairro;
        private TextBox txtNumero;
        private TextBox txtComplemento;
        private ComboBox cmbRG;
        private ComboBox cmbUF;
        private ComboBox cmbStatusCliente;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Button btnFechar;
        private Button btnExcluir;
        private Button btnAlterar;
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnCancelar;
        private MaskedTextBox mtxtCEP;
        private MaskedTextBox mtxtTelefone;
        private MaskedTextBox mtxtRgCliente;
        private MaskedTextBox mtxtCpfCliente;
        private DataGridView dtgCliente;
        private TextBox txtCredito;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn CPF;
        private DataGridViewTextBoxColumn Telefone;
        private DataGridViewTextBoxColumn Credito;
        private DataGridViewTextBoxColumn Status;
    }
}