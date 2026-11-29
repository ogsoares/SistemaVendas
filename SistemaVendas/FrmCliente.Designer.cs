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
            cmbStatus = new ComboBox();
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
            btnConsultar = new Button();
            btnSalvar = new Button();
            btnNovo = new Button();
            btnCancelar = new Button();
            mtxtCredito = new MaskedTextBox();
            mtxtCEP = new MaskedTextBox();
            mtxtTelefone = new MaskedTextBox();
            mtxtRG = new MaskedTextBox();
            maskedTextBox1 = new MaskedTextBox();
            SuspendLayout();
            // 
            // txtCodigoCliente
            // 
            txtCodigoCliente.Location = new Point(92, 41);
            txtCodigoCliente.MaxLength = 50;
            txtCodigoCliente.Name = "txtCodigoCliente";
            txtCodigoCliente.Size = new Size(156, 23);
            txtCodigoCliente.TabIndex = 0;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(410, 273);
            txtNumero.MaxLength = 6;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(55, 23);
            txtNumero.TabIndex = 1;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(92, 70);
            txtNomeCliente.MaxLength = 70;
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(208, 23);
            txtNomeCliente.TabIndex = 3;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(410, 215);
            txtBairro.MaxLength = 30;
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(162, 23);
            txtBairro.TabIndex = 5;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(410, 244);
            txtRua.MaxLength = 30;
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(162, 23);
            txtRua.TabIndex = 6;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(410, 157);
            txtCidade.MaxLength = 25;
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(162, 23);
            txtCidade.TabIndex = 7;
            // 
            // txtComplemento
            // 
            txtComplemento.Location = new Point(410, 302);
            txtComplemento.MaxLength = 50;
            txtComplemento.Name = "txtComplemento";
            txtComplemento.Size = new Size(162, 23);
            txtComplemento.TabIndex = 10;
            // 
            // cmbRG
            // 
            cmbRG.FormattingEnabled = true;
            cmbRG.Items.AddRange(new object[] { "AC", "AL", "AP ", "AM ", "BA ", "CE", "DF", "ES", "GO", "MA", "MT ", "MS ", "MG", "PA ", "PB ", "PR ", "PE", "PI", "RJ ", "RN", "RS ", "RO", "RR ", "SC ", "SP", "SE", "TO" });
            cmbRG.Location = new Point(92, 186);
            cmbRG.Name = "cmbRG";
            cmbRG.Size = new Size(55, 23);
            cmbRG.TabIndex = 12;
            // 
            // cmbUF
            // 
            cmbUF.FormattingEnabled = true;
            cmbUF.Items.AddRange(new object[] { "AL", "AP ", "AM ", "BA ", "CE", "DF", "ES", "GO", "MA", "MT ", "MS ", "MG", "PA ", "PB ", "PR ", "PE", "PI", "RJ ", "RN", "RS ", "RO", "RR ", "SC ", "SP", "SE", "TO" });
            cmbUF.Location = new Point(410, 186);
            cmbUF.Name = "cmbUF";
            cmbUF.Size = new Size(55, 23);
            cmbUF.TabIndex = 13;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(410, 70);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(162, 23);
            cmbStatus.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 49);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 15;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 78);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 16;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 136);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 17;
            label3.Text = "CPF:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(63, 165);
            label4.Name = "label4";
            label4.Size = new Size(25, 15);
            label4.TabIndex = 18;
            label4.Text = "RG:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 194);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 19;
            label5.Text = "UF do RG:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(374, 252);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 20;
            label6.Text = "Rua:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(350, 281);
            label7.Name = "label7";
            label7.Size = new Size(54, 15);
            label7.TabIndex = 21;
            label7.Text = "Número:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(317, 310);
            label8.Name = "label8";
            label8.Size = new Size(87, 15);
            label8.TabIndex = 22;
            label8.Text = "Complemento:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(363, 223);
            label9.Name = "label9";
            label9.Size = new Size(41, 15);
            label9.TabIndex = 23;
            label9.Text = "Bairro:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(357, 165);
            label10.Name = "label10";
            label10.Size = new Size(47, 15);
            label10.TabIndex = 24;
            label10.Text = "Cidade:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(373, 136);
            label11.Name = "label11";
            label11.Size = new Size(31, 15);
            label11.TabIndex = 25;
            label11.Text = "CEP:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(380, 194);
            label12.Name = "label12";
            label12.Size = new Size(24, 15);
            label12.TabIndex = 26;
            label12.Text = "UF:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(31, 223);
            label13.Name = "label13";
            label13.Size = new Size(55, 15);
            label13.TabIndex = 27;
            label13.Text = "Telefone:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(362, 78);
            label14.Name = "label14";
            label14.Size = new Size(42, 15);
            label14.TabIndex = 28;
            label14.Text = "Status:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(303, 49);
            label15.Name = "label15";
            label15.Size = new Size(101, 15);
            label15.TabIndex = 29;
            label15.Text = "Limite de Crédito:";
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(416, 12);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(75, 23);
            btnFechar.TabIndex = 35;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(335, 12);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 34;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(254, 12);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(75, 23);
            btnAlterar.TabIndex = 33;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(173, 12);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 32;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(92, 12);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 31;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(11, 12);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(75, 23);
            btnNovo.TabIndex = 30;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(497, 12);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 36;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // mtxtCredito
            // 
            mtxtCredito.Location = new Point(410, 41);
            mtxtCredito.Mask = "$999999.99";
            mtxtCredito.Name = "mtxtCredito";
            mtxtCredito.Size = new Size(96, 23);
            mtxtCredito.TabIndex = 37;
            // 
            // mtxtCEP
            // 
            mtxtCEP.Location = new Point(410, 128);
            mtxtCEP.Mask = "00000-000";
            mtxtCEP.Name = "mtxtCEP";
            mtxtCEP.Size = new Size(106, 23);
            mtxtCEP.TabIndex = 38;
            // 
            // mtxtTelefone
            // 
            mtxtTelefone.Location = new Point(92, 215);
            mtxtTelefone.Mask = "(00)00000-0000";
            mtxtTelefone.Name = "mtxtTelefone";
            mtxtTelefone.Size = new Size(92, 23);
            mtxtTelefone.TabIndex = 39;
            // 
            // mtxtRG
            // 
            mtxtRG.Location = new Point(92, 157);
            mtxtRG.Mask = "00,000,000-0";
            mtxtRG.Name = "mtxtRG";
            mtxtRG.Size = new Size(92, 23);
            mtxtRG.TabIndex = 40;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(92, 128);
            maskedTextBox1.Mask = "000,000,000-00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(92, 23);
            maskedTextBox1.TabIndex = 41;
            // 
            // FrmCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(maskedTextBox1);
            Controls.Add(mtxtRG);
            Controls.Add(mtxtTelefone);
            Controls.Add(mtxtCEP);
            Controls.Add(mtxtCredito);
            Controls.Add(btnCancelar);
            Controls.Add(btnFechar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnConsultar);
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
            Controls.Add(cmbStatus);
            Controls.Add(cmbUF);
            Controls.Add(cmbRG);
            Controls.Add(txtComplemento);
            Controls.Add(txtCidade);
            Controls.Add(txtRua);
            Controls.Add(txtBairro);
            Controls.Add(txtNomeCliente);
            Controls.Add(txtNumero);
            Controls.Add(txtCodigoCliente);
            Name = "FrmCliente";
            Text = "Cadastro de Clientes";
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
        private ComboBox cmbStatus;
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
        private Button btnConsultar;
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnCancelar;
        private MaskedTextBox mtxtCredito;
        private MaskedTextBox mtxtCEP;
        private MaskedTextBox mtxtTelefone;
        private MaskedTextBox mtxtRG;
        private MaskedTextBox maskedTextBox1;
    }
}