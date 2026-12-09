namespace SistemaVendas
{
    partial class FrmVendas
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
            txtVendedor = new TextBox();
            txtDataVenda = new TextBox();
            cmbCliente = new ComboBox();
            lblCreditoDisponivel = new Label();
            cmbProduto = new ComboBox();
            txtPrecoUnitario = new TextBox();
            numQuantidade = new NumericUpDown();
            btnAdicionarItem = new Button();
            btnRemoverItem = new Button();
            dtgItens = new DataGridView();
            lblTotalVenda = new Label();
            btnFinalizarVenda = new Button();
            btnCancelarVenda = new Button();
            btnFechar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            IdProduto = new DataGridViewTextBoxColumn();
            NomeProduto = new DataGridViewTextBoxColumn();
            Quantidade = new DataGridViewTextBoxColumn();
            PrecoUnitario = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgItens).BeginInit();
            SuspendLayout();
            // 
            // txtVendedor
            // 
            txtVendedor.Location = new Point(108, 25);
            txtVendedor.Name = "txtVendedor";
            txtVendedor.ReadOnly = true;
            txtVendedor.Size = new Size(183, 27);
            txtVendedor.TabIndex = 50;
            // 
            // txtDataVenda
            // 
            txtDataVenda.Location = new Point(351, 25);
            txtDataVenda.Name = "txtDataVenda";
            txtDataVenda.ReadOnly = true;
            txtDataVenda.Size = new Size(103, 27);
            txtDataVenda.TabIndex = 49;
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(524, 24);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(230, 28);
            cmbCliente.TabIndex = 0;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // lblCreditoDisponivel
            // 
            lblCreditoDisponivel.AutoSize = true;
            lblCreditoDisponivel.Location = new Point(760, 32);
            lblCreditoDisponivel.Name = "lblCreditoDisponivel";
            lblCreditoDisponivel.Size = new Size(50, 20);
            lblCreditoDisponivel.TabIndex = 3;
            lblCreditoDisponivel.Text = "label1";
            // 
            // cmbProduto
            // 
            cmbProduto.FormattingEnabled = true;
            cmbProduto.Location = new Point(108, 69);
            cmbProduto.Name = "cmbProduto";
            cmbProduto.Size = new Size(308, 28);
            cmbProduto.TabIndex = 2;
            cmbProduto.SelectedIndexChanged += cmbProduto_SelectedIndexChanged;
            // 
            // txtPrecoUnitario
            // 
            txtPrecoUnitario.Location = new Point(502, 68);
            txtPrecoUnitario.Name = "txtPrecoUnitario";
            txtPrecoUnitario.ReadOnly = true;
            txtPrecoUnitario.Size = new Size(104, 27);
            txtPrecoUnitario.TabIndex = 48;
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(655, 68);
            numQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(75, 27);
            numQuantidade.TabIndex = 3;
            numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdicionarItem
            // 
            btnAdicionarItem.Location = new Point(745, 68);
            btnAdicionarItem.Name = "btnAdicionarItem";
            btnAdicionarItem.Size = new Size(128, 29);
            btnAdicionarItem.TabIndex = 4;
            btnAdicionarItem.Text = "Adicionar Item";
            btnAdicionarItem.UseVisualStyleBackColor = true;
            btnAdicionarItem.Click += btnAdicionarItem_Click;
            // 
            // btnRemoverItem
            // 
            btnRemoverItem.Location = new Point(879, 68);
            btnRemoverItem.Name = "btnRemoverItem";
            btnRemoverItem.Size = new Size(127, 29);
            btnRemoverItem.TabIndex = 5;
            btnRemoverItem.Text = "Remover Item";
            btnRemoverItem.UseVisualStyleBackColor = true;
            btnRemoverItem.Click += btnRemoverItem_Click;
            // 
            // dtgItens
            // 
            dtgItens.AllowUserToAddRows = false;
            dtgItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgItens.Columns.AddRange(new DataGridViewColumn[] { IdProduto, NomeProduto, Quantidade, PrecoUnitario, Subtotal });
            dtgItens.Location = new Point(26, 113);
            dtgItens.Name = "dtgItens";
            dtgItens.ReadOnly = true;
            dtgItens.RowHeadersWidth = 51;
            dtgItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgItens.Size = new Size(980, 321);
            dtgItens.TabIndex = 9;
            // 
            // lblTotalVenda
            // 
            lblTotalVenda.AutoSize = true;
            lblTotalVenda.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVenda.Location = new Point(26, 462);
            lblTotalVenda.Name = "lblTotalVenda";
            lblTotalVenda.Size = new Size(79, 31);
            lblTotalVenda.TabIndex = 10;
            lblTotalVenda.Text = "label1";
            // 
            // btnFinalizarVenda
            // 
            btnFinalizarVenda.Location = new Point(612, 466);
            btnFinalizarVenda.Name = "btnFinalizarVenda";
            btnFinalizarVenda.Size = new Size(128, 31);
            btnFinalizarVenda.TabIndex = 6;
            btnFinalizarVenda.Text = "Finalizar Venda";
            btnFinalizarVenda.UseVisualStyleBackColor = true;
            btnFinalizarVenda.Click += btnFinalizarVenda_Click;
            // 
            // btnCancelarVenda
            // 
            btnCancelarVenda.Location = new Point(745, 465);
            btnCancelarVenda.Name = "btnCancelarVenda";
            btnCancelarVenda.Size = new Size(127, 29);
            btnCancelarVenda.TabIndex = 7;
            btnCancelarVenda.Text = "Cancelar Venda";
            btnCancelarVenda.UseVisualStyleBackColor = true;
            btnCancelarVenda.Click += btnCancelarVenda_Click;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(879, 462);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(127, 31);
            btnFechar.TabIndex = 8;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 32);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 14;
            label1.Text = "Vendedor:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(301, 32);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 15;
            label2.Text = "Data:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(460, 32);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 16;
            label3.Text = "Cliente:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(612, 74);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 17;
            label4.Text = "Qtd:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(422, 75);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 18;
            label5.Text = "Preço Un.:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(37, 75);
            label6.Name = "label6";
            label6.Size = new Size(65, 20);
            label6.TabIndex = 19;
            label6.Text = "Produto:";
            // 
            // IdProduto
            // 
            IdProduto.HeaderText = "Código";
            IdProduto.MinimumWidth = 6;
            IdProduto.Name = "IdProduto";
            IdProduto.ReadOnly = true;
            IdProduto.Width = 125;
            // 
            // NomeProduto
            // 
            NomeProduto.HeaderText = "Produto";
            NomeProduto.MinimumWidth = 6;
            NomeProduto.Name = "NomeProduto";
            NomeProduto.ReadOnly = true;
            NomeProduto.Width = 405;
            // 
            // Quantidade
            // 
            Quantidade.HeaderText = "Qtd";
            Quantidade.MinimumWidth = 6;
            Quantidade.Name = "Quantidade";
            Quantidade.ReadOnly = true;
            Quantidade.Width = 125;
            // 
            // PrecoUnitario
            // 
            PrecoUnitario.HeaderText = "Preço Unit.";
            PrecoUnitario.MinimumWidth = 6;
            PrecoUnitario.Name = "PrecoUnitario";
            PrecoUnitario.ReadOnly = true;
            PrecoUnitario.Width = 125;
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.MinimumWidth = 6;
            Subtotal.Name = "Subtotal";
            Subtotal.ReadOnly = true;
            Subtotal.Width = 150;
            // 
            // FrmVendas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 511);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnFechar);
            Controls.Add(btnCancelarVenda);
            Controls.Add(btnFinalizarVenda);
            Controls.Add(lblTotalVenda);
            Controls.Add(dtgItens);
            Controls.Add(btnRemoverItem);
            Controls.Add(btnAdicionarItem);
            Controls.Add(numQuantidade);
            Controls.Add(txtPrecoUnitario);
            Controls.Add(cmbProduto);
            Controls.Add(lblCreditoDisponivel);
            Controls.Add(cmbCliente);
            Controls.Add(txtDataVenda);
            Controls.Add(txtVendedor);
            Name = "FrmVendas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmVendas";
            Load += FrmVendas_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgItens).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVendedor;
        private TextBox txtDataVenda;
        private ComboBox cmbCliente;
        private Label lblCreditoDisponivel;
        private ComboBox cmbProduto;
        private TextBox txtPrecoUnitario;
        private NumericUpDown numQuantidade;
        private Button btnAdicionarItem;
        private Button btnRemoverItem;
        private DataGridView dtgItens;
        private Label lblTotalVenda;
        private Button btnFinalizarVenda;
        private Button btnCancelarVenda;
        private Button btnFechar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private DataGridViewTextBoxColumn IdProduto;
        private DataGridViewTextBoxColumn NomeProduto;
        private DataGridViewTextBoxColumn Quantidade;
        private DataGridViewTextBoxColumn PrecoUnitario;
        private DataGridViewTextBoxColumn Subtotal;
    }
}