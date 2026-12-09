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

                dtgVendas.AutoGenerateColumns = false;
                dtgVendas.DataSource = dt;

                CalcularTotais(dt);

                dtgVendas.ClearSelection();
                dtgItensVenda.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar faturamento:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularTotais(DataTable dt)
        {
            int qtdVendas = 0;
            decimal somaTotal = 0m;

            foreach (DataRow row in dt.Rows)
            {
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

                dtgItensVenda.AutoGenerateColumns = false;
                dtgItensVenda.DataSource = venda.ListarItensDaVenda(idVenda);
                dtgItensVenda.ClearSelection();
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
