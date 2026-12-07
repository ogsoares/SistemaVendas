using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmFaturamento : Form
    {
        public FrmFaturamento()
        {
            InitializeComponent();
        }

        private void FrmFaturamento_Load(object sender, EventArgs e)
        {
            dtpDataInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDataFim.Value = DateTime.Now.Date;

            CarregarVendas(dtpDataInicio.Value, dtpDataFim.Value);
        }

        private void CarregarVendas(DateTime? inicio, DateTime? fim)
        {
            try
            {
                Vendas venda = new Vendas();
                DataTable dt = venda.ListarVendasPorPeriodo(inicio, fim);

                dtgVendas.DataSource = dt;
                FormatarGridVendas();
                CalcularTotais(dt);

                dtgVendas.ClearSelection();
                dtgItensVenda.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar faturamento:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatarGridVendas()
        {
            if (dtgVendas.Columns.Count == 0) return;

            dtgVendas.Columns["CodigoVenda"].HeaderText = "Nº Venda";
            dtgVendas.Columns["CodigoVenda"].Width = 80;

            dtgVendas.Columns["DataVenda"].HeaderText = "Data / Hora";
            dtgVendas.Columns["DataVenda"].Width = 130;
            dtgVendas.Columns["DataVenda"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            dtgVendas.Columns["Cliente"].HeaderText = "Cliente";
            dtgVendas.Columns["Cliente"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dtgVendas.Columns["Vendedor"].HeaderText = "Vendedor";
            dtgVendas.Columns["Vendedor"].Width = 150;

            dtgVendas.Columns["ValorTotal"].HeaderText = "Valor Total";
            dtgVendas.Columns["ValorTotal"].Width = 110;
            dtgVendas.Columns["ValorTotal"].DefaultCellStyle.Format = "C2";
            dtgVendas.Columns["ValorTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dtgVendas.Columns["Status"].HeaderText = "Status";
            dtgVendas.Columns["Status"].Width = 90;
        }

        private void CalcularTotais(DataTable dt)
        {
            int qtdVendas = 0;
            decimal somaTotal = 0m;

            foreach (DataRow row in dt.Rows)
            {
                // Soma apenas vendas concluídas
                if (row["Status"].ToString().Equals("Concluida", StringComparison.OrdinalIgnoreCase))
                {
                    qtdVendas++;
                    somaTotal += Convert.ToDecimal(row["ValorTotal"]);
                }
            }

            lblQtdVendas.Text = $"Vendas no Período: {qtdVendas}";
            lblFaturamentoTotal.Text = $"Faturamento Total: {somaTotal:C2}";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (dtpDataInicio.Value.Date > dtpDataFim.Value.Date)
            {
                MessageBox.Show("A data inicial não pode ser maior que a data final.", "Filtro Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CarregarVendas(dtpDataInicio.Value, dtpDataFim.Value);
        }

        private void btnLimparFiltro_Click(object sender, EventArgs e)
        {
            CarregarVendas(null, null);
        }

        private void dtgVendas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int idVenda = Convert.ToInt32(dtgVendas.Rows[e.RowIndex].Cells["CodigoVenda"].Value);
                Vendas venda = new Vendas();
                dtgItensVenda.DataSource = venda.ListarItensDaVenda(idVenda);

                if (dtgItensVenda.Columns.Count > 0)
                {
                    dtgItensVenda.Columns["CodigoProduto"].HeaderText = "Cód.";
                    dtgItensVenda.Columns["CodigoProduto"].Width = 60;
                    dtgItensVenda.Columns["Produto"].HeaderText = "Produto";
                    dtgItensVenda.Columns["Produto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dtgItensVenda.Columns["Quantidade"].HeaderText = "Qtd";
                    dtgItensVenda.Columns["Quantidade"].Width = 60;
                    dtgItensVenda.Columns["PrecoUnitario"].HeaderText = "Preço Unit.";
                    dtgItensVenda.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
                    dtgItensVenda.Columns["Subtotal"].HeaderText = "Subtotal";
                    dtgItensVenda.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar itens da venda:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (!(dtgVendas.DataSource is DataTable dt) || dt.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados na tabela para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Arquivo CSV (*.csv)|*.csv";
                sfd.Title = "Salvar Relatório de Faturamento";
                sfd.FileName = $"Faturamento_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();

                        sb.AppendLine("Nº Venda;Data/Hora;Cliente;Vendedor;Valor Total;Status");

                        foreach (DataRow row in dt.Rows)
                        {
                            string id = row["CodigoVenda"].ToString();
                            string data = Convert.ToDateTime(row["DataVenda"]).ToString("dd/MM/yyyy HH:mm");
                            string cliente = row["Cliente"].ToString().Replace(";", ",");
                            string vendedor = row["Vendedor"].ToString().Replace(";", ",");
                            string valor = Convert.ToDecimal(row["ValorTotal"]).ToString("N2");
                            string status = row["Status"].ToString();

                            sb.AppendLine($"{id};{data};{cliente};{vendedor};{valor};{status}");
                        }

                        sb.AppendLine();
                        sb.AppendLine($";;;{lblQtdVendas.Text};{lblFaturamentoTotal.Text};");

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                        MessageBox.Show("Relatório CSV exportado com sucesso!", "Exportação Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao exportar arquivo CSV:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
