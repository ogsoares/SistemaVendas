using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmVendas : Form
    {
        private List<ItemVenda> carrinho = new List<ItemVenda>();
        private DataTable dtClientes;
        private DataTable dtProdutos;
        private decimal creditoClienteAtual = 0m;
        private decimal totalVendaAtual = 0m;
        private bool carregandoCombos = false;

        public FrmVendas()
        {
            InitializeComponent();
        }

        private void FrmVendas_Load(object sender, EventArgs e)
        {
            ConfigurarColunasGrid();

            txtVendedor.Text = $"{SessaoUsuario.Prontuario} - {SessaoUsuario.Nome}";
            txtDataVenda.Text = DateTime.Now.ToString("dd/MM/yyyy");

            CarregarClientesAtivos();
            CarregarProdutos();
            LimparTelaVenda();
        }

        private void CarregarClientesAtivos()
        {
            carregandoCombos = true;
            try
            {
                Cliente cli = new Cliente();
                DataTable todos = cli.ListarTodos();

                DataView dv = todos.DefaultView;
                dv.RowFilter = "statusCliente = 'Ativo'";
                dtClientes = dv.ToTable();

                cmbCliente.DisplayMember = "nome";
                cmbCliente.ValueMember = "idCliente";
                cmbCliente.DataSource = dtClientes;
                cmbCliente.SelectedIndex = -1;
            }
            finally
            {
                carregandoCombos = false;
            }
        }

        private void CarregarProdutos()
        {
            carregandoCombos = true;
            try
            {
                Produto prod = new Produto();
                dtProdutos = prod.ListarTodos();

                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember = "IdProduto";
                cmbProduto.DataSource = dtProdutos;
                cmbProduto.SelectedIndex = -1;
            }
            finally
            {
                carregandoCombos = false;
            }
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (carregandoCombos || cmbCliente.SelectedIndex < 0)
            {
                creditoClienteAtual = 0m;
                lblCreditoDisponivel.Text = "Crédito Disponível: R$ 0,00";
                lblCreditoDisponivel.ForeColor = Color.Black;
                return;
            }

            if (cmbCliente.SelectedItem is DataRowView drv)
            {
                creditoClienteAtual = Convert.ToDecimal(drv["credito"]);
                AtualizarExibicaoCredito();
            }
        }

        private void cmbProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (carregandoCombos || cmbProduto.SelectedIndex < 0)
            {
                txtPrecoUnitario.Clear();
                return;
            }

            if (cmbProduto.SelectedItem is DataRowView drv)
            {
                decimal preco = Convert.ToDecimal(drv["Preco"]);
                txtPrecoUnitario.Text = preco.ToString("N2");
                numQuantidade.Value = 1;
            }
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedIndex < 0 || !(cmbProduto.SelectedItem is DataRowView drv))
            {
                MessageBox.Show("Selecione um produto para adicionar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProduto.Focus();
                return;
            }

            int idProduto = Convert.ToInt32(drv["IdProduto"]);
            string nomeProduto = drv["Nome"].ToString();
            decimal precoUnitario = Convert.ToDecimal(drv["Preco"]);
            int quantidade = (int)numQuantidade.Value;

            ItemVenda itemExistente = carrinho.FirstOrDefault(i => i.IdProduto == idProduto);

            if (itemExistente != null)
            {
                itemExistente.Quantidade += quantidade;
            }
            else
            {
                carrinho.Add(new ItemVenda
                {
                    IdProduto = idProduto,
                    NomeProduto = nomeProduto,
                    Quantidade = quantidade,
                    PrecoUnitario = precoUnitario
                });
            }

            AtualizarGridCarrinho();

            cmbProduto.SelectedIndex = -1;
            txtPrecoUnitario.Clear();
            numQuantidade.Value = 1;
            cmbProduto.Focus();
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dtgItens.CurrentRow == null || dtgItens.CurrentRow.Index < 0)
            {
                MessageBox.Show("Selecione um item na tabela para remover.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idProduto = Convert.ToInt32(dtgItens.CurrentRow.Cells[0].Value);
            ItemVenda item = carrinho.FirstOrDefault(i => i.IdProduto == idProduto);

            if (item != null)
            {
                carrinho.Remove(item);
                AtualizarGridCarrinho();
            }
        }

        private void AtualizarGridCarrinho()
        {
            dtgItens.Rows.Clear();

            foreach (ItemVenda item in carrinho)
            {
                dtgItens.Rows.Add(
                    item.IdProduto,
                    item.NomeProduto,
                    item.Quantidade,
                    item.PrecoUnitario.ToString("C2"),
                    item.Subtotal.ToString("C2")
                );
            }

            dtgItens.ClearSelection();
            totalVendaAtual = carrinho.Sum(i => i.Subtotal);
            lblTotalVenda.Text = $"Total da Venda: {totalVendaAtual:C2}";

            AtualizarExibicaoCredito();
        }

        private void AtualizarExibicaoCredito()
        {
            lblCreditoDisponivel.Text = $"Crédito Disponível: {creditoClienteAtual:C2}";

            if (cmbCliente.SelectedIndex >= 0 && totalVendaAtual > creditoClienteAtual)
            {
                lblCreditoDisponivel.ForeColor = Color.Red;
            }
            else
            {
                lblCreditoDisponivel.ForeColor = Color.DarkGreen;
            }
        }

        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione o Cliente antes de finalizar a venda.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus();
                return;
            }

            if (carrinho.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto ao carrinho.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProduto.Focus();
                return;
            }

            if (totalVendaAtual > creditoClienteAtual)
            {
                MessageBox.Show(
                    $"Limite de crédito insuficiente!\n\n" +
                    $"Total da Venda: {totalVendaAtual:C2}\n" +
                    $"Crédito Disponível: {creditoClienteAtual:C2}",
                    "Crédito Insuficiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                $"Confirmar a venda no valor de {totalVendaAtual:C2}?\n" +
                $"O valor será descontado do limite de crédito do cliente.",
                "Finalizar Venda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                Vendas novaVenda = new Vendas
                {
                    IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                    IdUsuario = SessaoUsuario.IdUsuario,
                    ValorTotal = totalVendaAtual,
                    Itens = carrinho
                };

                if (novaVenda.FinalizarVenda())
                {
                    MessageBox.Show(
                        $"Venda Nº {novaVenda.IdVenda} realizada com sucesso!\n" +
                        $"Novo saldo de crédito do cliente: {(creditoClienteAtual - totalVendaAtual):C2}",
                        "Venda Concluída",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CarregarClientesAtivos();
                    LimparTelaVenda();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao finalizar a venda:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelarVenda_Click(object sender, EventArgs e)
        {
            if (carrinho.Count > 0)
            {
                DialogResult resp = MessageBox.Show("Deseja limpar todos os itens da venda atual?", "Cancelar Venda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp != DialogResult.Yes) return;
            }

            LimparTelaVenda();
        }

        private void ConfigurarColunasGrid()
        {
            dtgItens.Columns.Clear();
            dtgItens.Columns.Add("IdProduto", "Código");
            dtgItens.Columns.Add("NomeProduto", "Produto");
            dtgItens.Columns.Add("Quantidade", "Qtd");
            dtgItens.Columns.Add("PrecoUnitario", "Preço Unit.");
            dtgItens.Columns.Add("Subtotal", "Subtotal");

            dtgItens.Columns["IdProduto"].Width = 70;
            dtgItens.Columns["NomeProduto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dtgItens.Columns["Quantidade"].Width = 60;
            dtgItens.Columns["PrecoUnitario"].Width = 100;
            dtgItens.Columns["Subtotal"].Width = 100;
        }

        private void LimparTelaVenda()
        {
            carrinho.Clear();
            dtgItens.Rows.Clear();
            cmbCliente.SelectedIndex = -1;
            cmbProduto.SelectedIndex = -1;
            txtPrecoUnitario.Clear();
            numQuantidade.Value = 1;
            totalVendaAtual = 0m;
            creditoClienteAtual = 0m;
            lblTotalVenda.Text = "Total da Venda: R$ 0,00";
            lblCreditoDisponivel.Text = "Crédito Disponível: R$ 0,00";
            lblCreditoDisponivel.ForeColor = Color.Black;
        }
        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
