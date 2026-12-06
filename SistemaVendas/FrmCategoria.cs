using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmCategoria : Form
    {

        private enum Rotina
        {
            Consulta,
            Inclusao,
            Alteracao
        }

        private Rotina Modo = Rotina.Consulta;
        private bool categoriaCarregado = false;
        private Categoria categoriaAtual = new Categoria();

        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (Modo == Rotina.Alteracao && categoriaCarregado)
            {
                ExibirCategoria(categoriaAtual);
                PrepararConsulta(true);
            }
            else if (Modo == Rotina.Inclusao)
            {
                PrepararConsulta(false);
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
                Categoria novaCategoria = CriarCategoriaComDadosDoFormulario();

                try
                {
                    if (novaCategoria.Incluir())
                    {
                        categoriaAtual = novaCategoria;
                        ExibirCategoria(categoriaAtual);
                        txtCodigoCategoria.Text = categoriaAtual.IdCategoria.ToString();
                        PrepararConsulta(true);
                        MessageBox.Show("Categoria Incluída Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Não Foi Possível Incluir a Categoria.");
                    }
                }
                catch (Exception ex)
                {
                    ExibirErroBanco("incluir", ex);
                }
            }
            else if (Modo == Rotina.Alteracao)
            {
                if (!categoriaCarregado)
                {
                    MessageBox.Show("Consulte Uma Categoria Antes de Alterá-la.");
                    return;
                }

                Categoria categoriaAlterado = CriarCategoriaComDadosDoFormulario();
                categoriaAlterado.IdCategoria = categoriaAtual.IdCategoria;

                try
                {
                    if (categoriaAlterado.Alterar())
                    {
                        categoriaAtual = categoriaAlterado;
                        ExibirCategoria(categoriaAtual);
                        PrepararConsulta(true);
                        MessageBox.Show("Categoria Alterada Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nenhuma Categoria Foi Alterada.");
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

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodigoCategoria.Text.Trim(), out int idCategoria))
            {
                PrepararConsulta(false);
                MessageBox.Show("Digite um Código de Categoria Numérica.");
                txtCodigoCategoria.Focus();
                txtCodigoCategoria.SelectAll();
                return;
            }

            PrepararConsulta(false);

            Categoria categoriaConsultada = new Categoria();

            try
            {
                if (categoriaConsultada.Consultar(idCategoria))
                {
                    categoriaAtual = categoriaConsultada;
                    ExibirCategoria(categoriaAtual);
                    PrepararConsulta(true);
                    MessageBox.Show("Categoria Encontrada.");
                }
                else
                {
                    PrepararConsulta(false);
                    MessageBox.Show("Não Foi Encontrada Categoria Com Esse Código.");
                    txtCodigoCategoria.Focus();
                }
            }
            catch (Exception ex)
            {
                ExibirErroBanco("consultar", ex);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (Modo != Rotina.Consulta || !categoriaCarregado)
            {
                MessageBox.Show("Consulte Uma Categoria Antes de Excluí-la.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Confirma a Exclusão Desta Categoria?\n\n" +
                "Código: " + categoriaAtual.IdCategoria + "\n" +
                "Nome: " + categoriaAtual.Nome,
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                if (categoriaAtual.Excluir())
                {
                    MessageBox.Show("Categoria Excluída Com Sucesso.");
                    PrepararConsulta(false);
                    AtualizarGrid();
                }
                else
                {
                    MessageBox.Show("A Categoria Não Foi Encontrada Para Exclusão.");
                    PrepararConsulta(false);
                }
            }
            catch (Exception ex)
            {
                ExibirErroBanco("excluir", ex);
            }
        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            PrepararConsulta(false);
            AtualizarGrid();
        }

        private void PrepararConsulta(bool encontrouCategoria)
        {
            Modo = Rotina.Consulta;
            categoriaCarregado = encontrouCategoria;

            txtNomeCategoria.Enabled = true;
            btnConsultar.Enabled = true;

            DefinirCamposEditaveis(false);

            btnNovo.Enabled = true;
            btnAlterar.Enabled = encontrouCategoria;
            btnExcluir.Enabled = encontrouCategoria;
            btnSalvar.Enabled = false;
            btnCancelar.Enabled = false;
            btnFechar.Enabled = true;

            if (!encontrouCategoria)
            {
                LimparCamposDados();
                categoriaAtual = new Categoria();
            }
        }

        private void PrepararInclusao()
        {
            Modo = Rotina.Inclusao;
            categoriaCarregado = false;
            categoriaAtual = new Categoria();
            LimparCamposDados();

            DefinirCamposEditaveis(true);
            txtCodigoCategoria.ReadOnly = true;

            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;

            txtNomeCategoria.Focus();
        }

        private void PrepararAlteracao()
        {
            if (!categoriaCarregado)
                return;

            Modo = Rotina.Alteracao;

            DefinirCamposEditaveis(true);
            txtCodigoCategoria.ReadOnly = true;

            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;

            txtNomeCategoria.Focus();
        }

        private void DefinirCamposEditaveis(bool editaveis)
        {
            txtCodigoCategoria.ReadOnly = !editaveis;
            txtNomeCategoria.ReadOnly = !editaveis;
            txtPesquisaCategoria.ReadOnly = editaveis;
        }

        private void LimparCamposDados()
        {
            txtCodigoCategoria.Clear();
            txtNomeCategoria.Clear();
        }

        private void ExibirCategoria(Categoria categoria)
        {
            txtCodigoCategoria.Text = categoria.IdCategoria.ToString();
            txtNomeCategoria.Text = categoria.Nome;
        }

        private Categoria CriarCategoriaComDadosDoFormulario()
        {
            Categoria Ca = new Categoria();
            Ca.Nome = txtNomeCategoria.Text.Trim();
            return Ca;

        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNomeCategoria.Text))
            {
                MessageBox.Show("Informe o Nome da Categoria.");
                txtNomeCategoria.Focus();
                return false;
            }

            return true;
        }

        private void AtualizarGrid()
        {
            Categoria cat = new Categoria();

            dtgCategoria.AutoGenerateColumns = true;
            dtgCategoria.DataSource = cat.ListarTodas();
        }

        private void ExibirErroBanco(string operacao, Exception ex)
        {
            MessageBox.Show(
                "Erro ao " + operacao + " o cliente:\n" + ex.Message,
                "Erro no banco de dados",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void dtgCategoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dtgCategoria.Rows[e.RowIndex];

                txtCodigoCategoria.Text = linha.Cells[0].Value?.ToString();
                txtNomeCategoria.Text = linha.Cells[1].Value?.ToString();
            }
        }

        private void txtPesquisaCategoria_TextChanged(object sender, EventArgs e)
        {
            if (dtgCategoria.DataSource is DataTable dt)
            {
                string texto = txtPesquisaCategoria.Text.Trim().Replace("'", "''");

                if (string.IsNullOrEmpty(texto))
                {
                    // Se o campo estiver vazio, remove o filtro e mostra tudo
                    dt.DefaultView.RowFilter = "";

                    PrepararConsulta(false);
                }
                else
                {
                    // Pesquisa se o texto aparece no Nome OU no IdCategoria
                    dt.DefaultView.RowFilter = string.Format(
                        "Nome LIKE '%{0}%' OR CONVERT(IdCategoria, 'System.String') LIKE '%{0}%'",
                        texto
                    );

                    PrepararConsulta(true);
                }
            }
        }
    }
}
