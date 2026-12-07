using CRUD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace SistemaVendas
{
    public partial class FrmProduto : Form
    {
        private enum Rotina
        {
            Consulta,
            Inclusao,
            Alteracao
        }

        private Rotina Modo = Rotina.Consulta;
        private bool ProdutoCarregado = false;
        private bool preenchendoCampos = false;
        private Produto ProdutoAtual = new Produto();

        public FrmProduto()
        {
            InitializeComponent();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            preenchendoCampos = true;
            try
            {
                if (Modo == Rotina.Alteracao && ProdutoCarregado)
                {
                    ExibirProduto(ProdutoAtual);
                    PrepararConsulta(true);
                }
                else
                {
                    PrepararConsulta(false);
                    if (dtgProduto.DataSource is DataTable dt)
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                    dtgProduto.ClearSelection();
                    dtgProduto.CurrentCell = null;
                }
            }
            finally
            {
                preenchendoCampos = false;
            }
        }


        private void txtPreco_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            PrepararInclusao();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            PrepararAlteracao();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            if (Modo == Rotina.Inclusao)
            {
                Produto novoProduto = CriarProdutoComDadosDoFormulario();

                try
                {
                    if (novoProduto.Incluir())
                    {
                        ProdutoAtual = novoProduto;
                        preenchendoCampos = true;
                        ExibirProduto(ProdutoAtual);
                        PrepararConsulta(true);
                        preenchendoCampos = false;
                        MessageBox.Show("Produto Incluído Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Não Foi Possível Incluir a Produto.");
                    }
                }
                catch (Exception ex)
                {
                    ExibirErroBanco("incluir", ex);
                }
            }
            else if (Modo == Rotina.Alteracao)
            {
                if (!ProdutoCarregado)
                {
                    MessageBox.Show("Consulte Um Produto Antes de Alterá-lo.");
                    return;
                }

                Produto ProdutoAlterado = CriarProdutoComDadosDoFormulario();
                ProdutoAlterado.IdProduto = ProdutoAtual.IdProduto;

                try
                {
                    if (ProdutoAlterado.Alterar())
                    {
                        ProdutoAtual = ProdutoAlterado;
                        preenchendoCampos = true;
                        ExibirProduto(ProdutoAtual);
                        PrepararConsulta(true);
                        preenchendoCampos = false;
                        MessageBox.Show("Produto Alterado Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum Produto Foi Alterada.");
                    }
                }
                catch (Exception ex)
                {
                    ExibirErroBanco("alterar", ex);
                }
            }
            else
            {
                MessageBox.Show("Inicie Uma Inclusão ou Alteração Antes de Salvar.");
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (Modo != Rotina.Consulta || !ProdutoCarregado)
            {
                MessageBox.Show("Consulte Um Produto Antes de Excluí-lo.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Confirma a Exclusão Deste Produto?\n\n" +
                "Código: " + ProdutoAtual.IdProduto + "\n" +
                "Nome: " + ProdutoAtual.Nome,
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                if (ProdutoAtual.Excluir())
                {
                    MessageBox.Show("Produto Excluído Com Sucesso.");
                    PrepararConsulta(false);
                    AtualizarGrid();
                }
                else
                {
                    MessageBox.Show("O Produto Não Foi Encontrado Para Exclusão.");
                    PrepararConsulta(false);
                }
            }
            catch (Exception ex)
            {
                ExibirErroBanco("excluir", ex);
            }
        }

        private void FrmProduto_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
            PrepararConsulta(false);
            AtualizarGrid();
        }

        private void CarregarCategorias()
        {
            preenchendoCampos = true;
            try
            {
                Categoria cat = new Categoria();
                cmbCategoria.DataSource = cat.ListarTodas();
                cmbCategoria.DisplayMember = "Nome";
                cmbCategoria.ValueMember = "IdCategoria";
                cmbCategoria.SelectedIndex = -1;
            }
            finally
            {
                preenchendoCampos = false;
            }
        }

        private void ExibirProduto(Produto prod)
        {
            txtCodigoProduto.Text = prod.IdProduto.ToString();
            txtNomeProduto.Text = prod.Nome;
            txtPreco.Text = prod.Preco > 0 ? prod.Preco.ToString("N2") : "";
            cmbCategoria.SelectedValue = prod.IdCategoria;
        }

        private bool TentarObterPreco(out decimal preco)
        {
            string textoLimpo = txtPreco.Text.Replace("R$", "").Replace("_", "").Trim();
            return decimal.TryParse(textoLimpo, out preco);
        }

        private void PrepararConsulta(bool encontrouProduto)
        {
            Modo = Rotina.Consulta;
            ProdutoCarregado = encontrouProduto;

            txtCodigoProduto.Enabled = true;
            txtCodigoProduto.ReadOnly = false;
            txtNomeProduto.Enabled = true;
            txtNomeProduto.ReadOnly = false;
            txtPreco.Enabled = true;
            txtPreco.ReadOnly = false;
            cmbCategoria.Enabled = true;

            btnNovo.Enabled = true;
            btnAlterar.Enabled = encontrouProduto;
            btnExcluir.Enabled = encontrouProduto;
            btnSalvar.Enabled = false;
            btnCancelar.Enabled = encontrouProduto;
            btnFechar.Enabled = true;

            if (!encontrouProduto)
            {
                LimparCamposDados();
                ProdutoAtual = new Produto();
            }
        }

        private void PrepararInclusao()
        {
            Modo = Rotina.Inclusao;
            ProdutoCarregado = false;
            ProdutoAtual = new Produto();
            LimparCamposDados();

            DefinirCamposEditaveis(true);
            txtCodigoProduto.ReadOnly = true;
            cmbCategoria.Enabled = true;

            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;

            txtNomeProduto.Focus();
        }

        private void PrepararAlteracao()
        {
            if (!ProdutoCarregado)
                return;

            Modo = Rotina.Alteracao;

            DefinirCamposEditaveis(true);
            txtCodigoProduto.ReadOnly = true;

            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;

            txtNomeProduto.Focus();
        }

        private void DefinirCamposEditaveis(bool editaveis)
        {
            txtCodigoProduto.ReadOnly = !editaveis;
            txtNomeProduto.ReadOnly = !editaveis;
            txtPreco.ReadOnly = !editaveis;
            cmbCategoria.Enabled = editaveis;
        }

        private void LimparCamposDados()
        {
            txtCodigoProduto.Clear();
            txtNomeProduto.Clear();
            cmbCategoria.SelectedIndex = -1;
            txtPreco.Clear();
        }

        private Produto CriarProdutoComDadosDoFormulario()
        {
            TentarObterPreco(out decimal preco);

            return new Produto
            {
                Nome = txtNomeProduto.Text.Trim(),
                Preco = preco,
                IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue)
            };
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNomeProduto.Text))
            {
                MessageBox.Show("Informe o Nome do Produto.");
                txtNomeProduto.Focus();
                return false;
            }

            if (!TentarObterPreco(out decimal preco) || preco <= 0)
            {
                MessageBox.Show("Informe um Preço válido maior que zero.");
                txtPreco.Focus();
                return false;
            }

            if (cmbCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione uma Categoria.");
                cmbCategoria.Focus();
                return false;
            }

            return true;
        }

        private void AtualizarGrid()
        {
            preenchendoCampos = true;
            try
            {
                Produto prod = new Produto();
                dtgProduto.AutoGenerateColumns = false;
                dtgProduto.DataSource = prod.ListarTodos();
                dtgProduto.ClearSelection();
                dtgProduto.CurrentCell = null;
            }
            finally
            {
                preenchendoCampos = false;
            }
        }

        private void FiltrarGrid()
        {
            if (Modo != Rotina.Consulta || preenchendoCampos)
                return;

            if (dtgProduto.DataSource is DataTable dt)
            {
                List<string> filtros = new List<string>();

                string codigo = txtCodigoProduto.Text.Trim().Replace("'", "''");
                string nome = txtNomeProduto.Text.Trim().Replace("'", "''");

                if (!string.IsNullOrEmpty(codigo))
                {
                    filtros.Add($"CONVERT(IdProduto, 'System.String') LIKE '%{codigo}%'");
                }

                if (!string.IsNullOrEmpty(nome))
                {
                    filtros.Add($"Nome LIKE '%{nome}%'");
                }

                if (!string.IsNullOrEmpty(txtPreco.Text))
                {
                    string precoFiltro = txtPreco.Text.Replace(".", "").Replace(",", ".");
                    filtros.Add($"CONVERT(Preco, 'System.String') LIKE '%{precoFiltro}%'");
                }

                if (cmbCategoria.SelectedIndex >= 0 && cmbCategoria.SelectedValue != null)
                {
                    filtros.Add($"IdCategoria = {cmbCategoria.SelectedValue}");
                }

                dt.DefaultView.RowFilter = string.Join(" AND ", filtros);
                btnCancelar.Enabled = filtros.Count > 0 || ProdutoCarregado;
            }
        }

        private void ExibirErroBanco(string operacao, Exception ex)
        {
            MessageBox.Show(
                "Erro ao " + operacao + " o cliente:\n" + ex.Message,
                "Erro no banco de dados",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void txtCodigoProduto_TextChanged(object sender, EventArgs e)
        {
            FiltrarGrid();
        }

        private void txtNomeProduto_TextChanged(object sender, EventArgs e)
        {
            FiltrarGrid();
        }
        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarGrid();
        }

        private void txtPreco_TextChanged(object sender, EventArgs e)
        {
            txtPreco.TextChanged -= txtPreco_TextChanged;

            try
            {
                string apenasNumeros = new string(txtPreco.Text.Where(char.IsDigit).ToArray());

                if (string.IsNullOrEmpty(apenasNumeros) || long.Parse(apenasNumeros) == 0)
                {
                    txtPreco.Text = "";
                }
                else
                {
                    decimal valor = decimal.Parse(apenasNumeros) / 100m;
                    txtPreco.Text = valor.ToString("N2");

                    txtPreco.SelectionStart = txtPreco.Text.Length;
                }
            }
            finally
            {
                txtPreco.TextChanged += txtPreco_TextChanged;
            }

            FiltrarGrid();
        }

        private void dtgProduto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Modo != Rotina.Consulta || preenchendoCampos)
                return;

            if (e.RowIndex < 0)
                return;

            preenchendoCampos = true;

            try
            {
                if (dtgProduto.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
                {
                    ProdutoAtual = new Produto
                    {
                        IdProduto = Convert.ToInt32(drv["IdProduto"]),
                        Nome = drv["Nome"].ToString(),
                        Preco = Convert.ToDecimal(drv["Preco"]),
                        IdCategoria = Convert.ToInt32(drv["IdCategoria"])
                    };

                    ExibirProduto(ProdutoAtual);
                    PrepararConsulta(true);
                }
            }
            catch (Exception ex)
            {
                ExibirErroBanco("consultar", ex);
            }
            finally
            {
                preenchendoCampos = false;
            }
        }

        private void FrmProduto_Shown(object sender, EventArgs e)
        {
            preenchendoCampos = true;
            try
            {
                dtgProduto.ClearSelection();
                dtgProduto.CurrentCell = null;
                PrepararConsulta(false);
            }
            finally
            {
                preenchendoCampos = false;
            }
        }
    }
}
