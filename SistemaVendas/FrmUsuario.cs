using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmUsuario : Form
    {
        private enum Rotina
        {
            Consulta,
            Inclusao,
            Alteracao
        }

        private Rotina Modo = Rotina.Consulta;
        private bool UsuarioCarregado = false;
        private bool preenchendoCampos = false;
        private Usuario UsuarioAtual = new Usuario();

        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            CarregarCombos();
            PrepararConsulta(false);
            AtualizarGrid();
        }

        private void FrmUsuario_Shown(object sender, EventArgs e)
        {
            preenchendoCampos = true;
            try
            {
                dtgUsuario.ClearSelection();
                dtgUsuario.CurrentCell = null;
                PrepararConsulta(false);
            }
            finally
            {
                preenchendoCampos = false;
            }
        }

        private void CarregarCombos()
        {
            preenchendoCampos = true;
            try
            {
                cmbCargo.Items.Clear();
                cmbCargo.Items.AddRange(new object[] { "Administrador", "Financeiro", "Vendedor" });
                cmbCargo.SelectedIndex = -1;

                cbStatusUsuario.Items.Clear();
                cbStatusUsuario.Items.AddRange(new object[] { "Ativo", "Inativo" });
                cbStatusUsuario.SelectedIndex = -1;
            }
            finally
            {
                preenchendoCampos = false;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (UsuarioAtual.IdUsuario == SessaoUsuario.IdUsuario)
            {
                MessageBox.Show("Você não pode excluir o próprio usuário que está logado no sistema.", "Ação Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            preenchendoCampos = true;
            try
            {
                if (Modo == Rotina.Alteracao && UsuarioCarregado)
                {
                    ExibirUsuario(UsuarioAtual);
                    PrepararConsulta(true);
                }
                else
                {
                    PrepararConsulta(false);
                    if (dtgUsuario.DataSource is DataTable dt)
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                    dtgUsuario.ClearSelection();
                    dtgUsuario.CurrentCell = null;
                }
            }
            finally
            {
                preenchendoCampos = false;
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
                Usuario novoUsuario = CriarUsuarioComDadosDoFormulario();

                try
                {
                    if (novoUsuario.Incluir())
                    {
                        UsuarioAtual = novoUsuario;
                        preenchendoCampos = true;
                        ExibirUsuario(UsuarioAtual);
                        PrepararConsulta(true);
                        preenchendoCampos = false;

                        MessageBox.Show("Usuário Incluído Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Não Foi Possível Incluir o Usuário.");
                    }
                }
                catch (Exception ex)
                {
                    ExibirErroBanco("incluir", ex);
                }
            }
            else if (Modo == Rotina.Alteracao)
            {
                if (!UsuarioCarregado)
                {
                    MessageBox.Show("Consulte Um Usuário Antes de Alterá-lo.");
                    return;
                }

                Usuario usuarioAlterado = CriarUsuarioComDadosDoFormulario();
                usuarioAlterado.IdUsuario = UsuarioAtual.IdUsuario;

                try
                {
                    if (usuarioAlterado.Alterar())
                    {
                        UsuarioAtual = usuarioAlterado;
                        preenchendoCampos = true;
                        ExibirUsuario(UsuarioAtual);
                        PrepararConsulta(true);
                        preenchendoCampos = false;

                        MessageBox.Show("Usuário Alterado Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum Usuário Foi Alterado.");
                    }
                }
                catch (Exception ex)
                {
                    ExibirErroBanco("alterar", ex);
                }
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (Modo != Rotina.Consulta || !UsuarioCarregado)
            {
                MessageBox.Show("Selecione Um Usuário Antes de Excluí-lo.");
                return;
            }

            if (UsuarioAtual.IdUsuario == SessaoUsuario.IdUsuario)
            {
                MessageBox.Show("Você não pode excluir o próprio usuário que está logado no sistema.", "Ação Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Confirma a Exclusão Deste Usuário?\n\n" +
                "Código: " + UsuarioAtual.IdUsuario + "\n" +
                "Nome: " + UsuarioAtual.Nome,
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                if (UsuarioAtual.Excluir())
                {
                    MessageBox.Show("Usuário Excluído Com Sucesso.");
                    PrepararConsulta(false);
                    AtualizarGrid();
                }
                else
                {
                    MessageBox.Show("O Usuário Não Foi Encontrado Para Exclusão.");
                    PrepararConsulta(false);
                }
            }
            catch (Exception ex)
            {
                ExibirErroBanco("excluir", ex);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PrepararConsulta(bool encontrouUsuario)
        {
            Modo = Rotina.Consulta;
            UsuarioCarregado = encontrouUsuario;

            txtCodigoUsuario.Enabled = true;
            txtCodigoUsuario.ReadOnly = false;
            txtNomeUsuario.Enabled = true;
            txtNomeUsuario.ReadOnly = false;
            txtProntuarioUsuario.Enabled = true;
            txtProntuarioUsuario.ReadOnly = false;
            mtxtCpfUsuario.Enabled = true;
            mtxtCpfUsuario.ReadOnly = false;
            txtSenhaUsuario.Enabled = false;
            cmbCargo.Enabled = true;
            cbStatusUsuario.Enabled = true;

            btnNovo.Enabled = true;
            btnAlterar.Enabled = encontrouUsuario;
            btnExcluir.Enabled = encontrouUsuario;
            btnSalvar.Enabled = false;
            btnCancelar.Enabled = encontrouUsuario;
            btnFechar.Enabled = true;

            if (!encontrouUsuario)
            {
                LimparCamposDados();
                UsuarioAtual = new Usuario();
            }
        }

        private void PrepararInclusao()
        {
            Modo = Rotina.Inclusao;
            UsuarioCarregado = false;
            UsuarioAtual = new Usuario();
            LimparCamposDados();

            DefinirCamposEditaveis(true);
            txtCodigoUsuario.ReadOnly = true;
            cbStatusUsuario.SelectedItem = "Ativo";

            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;

            txtNomeUsuario.Focus();
        }

        private void PrepararAlteracao()
        {
            if (!UsuarioCarregado)
                return;

            Modo = Rotina.Alteracao;

            DefinirCamposEditaveis(true);
            txtCodigoUsuario.ReadOnly = true;

            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;

            txtNomeUsuario.Focus();
        }

        private void DefinirCamposEditaveis(bool editaveis)
        {
            txtCodigoUsuario.ReadOnly = !editaveis;
            txtNomeUsuario.ReadOnly = !editaveis;
            txtProntuarioUsuario.ReadOnly = !editaveis;
            mtxtCpfUsuario.ReadOnly = !editaveis;
            txtSenhaUsuario.Enabled = editaveis;
            txtSenhaUsuario.ReadOnly = !editaveis;
            cmbCargo.Enabled = editaveis;
            cbStatusUsuario.Enabled = editaveis;
        }

        private void LimparCamposDados()
        {
            txtCodigoUsuario.Clear();
            txtNomeUsuario.Clear();
            txtProntuarioUsuario.Clear();
            mtxtCpfUsuario.Clear();
            txtSenhaUsuario.Clear();
            cmbCargo.SelectedIndex = -1;
            cbStatusUsuario.SelectedIndex = -1;
        }

        private void ExibirUsuario(Usuario user)
        {
            txtCodigoUsuario.Text = user.IdUsuario.ToString();
            txtNomeUsuario.Text = user.Nome;
            txtProntuarioUsuario.Text = user.Prontuario;
            mtxtCpfUsuario.Text = user.Cpf;
            txtSenhaUsuario.Text = user.Senha;
            cmbCargo.SelectedItem = user.Cargo;
            cbStatusUsuario.SelectedItem = user.StatusUsuario;
        }

        private void ExibirErroBanco(string operacao, Exception ex)
        {
            if (ex is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
            {
                MessageBox.Show("Já existe um usuário cadastrado com este Prontuário ou CPF.", "Registro Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Erro ao " + operacao + " o usuário:\n" + ex.Message, "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private Usuario CriarUsuarioComDadosDoFormulario()
        {
            string cpfLimpo = Regex.Replace(mtxtCpfUsuario.Text, @"[^\d]", "");
            return new Usuario
            {
                Nome = txtNomeUsuario.Text.Trim(),
                Prontuario = txtProntuarioUsuario.Text.Trim().ToUpper(),
                Cpf = cpfLimpo,
                Senha = txtSenhaUsuario.Text,
                Cargo = cmbCargo.SelectedItem.ToString(),
                StatusUsuario = cbStatusUsuario.SelectedItem.ToString()
            };
        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNomeUsuario.Text))
            {
                MessageBox.Show("Informe o Nome do Usuário.");
                txtNomeUsuario.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtProntuarioUsuario.Text))
            {
                MessageBox.Show("Informe o Prontuário do Usuário.");
                txtProntuarioUsuario.Focus();
                return false;
            }
            if (!Rotinas.ValidaCPF(mtxtCpfUsuario.Text))
            {
                MessageBox.Show("CPF inválido. Verifique os números digitados.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtCpfUsuario.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSenhaUsuario.Text) || txtSenhaUsuario.Text.Length < 4)
            {
                MessageBox.Show("Informe uma Senha com pelo menos 4 caracteres.");
                txtSenhaUsuario.Focus();
                return false;
            }
            if (cmbCargo.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione o Cargo do Usuário.");
                cmbCargo.Focus();
                return false;
            }
            if (cbStatusUsuario.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione o Status do Usuário.");
                cbStatusUsuario.Focus();
                return false;
            }
            return true;
        }

        private void AtualizarGrid()
        {
            preenchendoCampos = true;
            try
            {
                Usuario user = new Usuario();
                dtgUsuario.AutoGenerateColumns = false;
                dtgUsuario.DataSource = user.ListarTodos();
                dtgUsuario.ClearSelection();
                dtgUsuario.CurrentCell = null;
            }
            finally
            {
                preenchendoCampos = false;
            }
        }
        private void dtgUsuario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Modo != Rotina.Consulta || preenchendoCampos)
                return;
            if (e.RowIndex < 0)
                return;
            preenchendoCampos = true;
            try
            {
                if (dtgUsuario.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
                {
                    int idUsuario = Convert.ToInt32(drv["idUsuario"]);
                    Usuario userConsultado = new Usuario();
                    if (userConsultado.Consultar(idUsuario))
                    {
                        UsuarioAtual = userConsultado;
                        ExibirUsuario(UsuarioAtual);
                        PrepararConsulta(true);
                    }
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
        private void FiltrarGrid()
        {
            if (Modo != Rotina.Consulta || preenchendoCampos)
                return;
            if (dtgUsuario.DataSource is DataTable dt)
            {
                List<string> filtros = new List<string>();
                string codigo = txtCodigoUsuario.Text.Trim().Replace("'", "''");
                string nome = txtNomeUsuario.Text.Trim().Replace("'", "''");
                string prontuario = txtProntuarioUsuario.Text.Trim().Replace("'", "''");
                string cpf = Regex.Replace(mtxtCpfUsuario.Text, @"[^\d]", "");

                if (!string.IsNullOrEmpty(codigo))
                    filtros.Add($"CONVERT(idUsuario, 'System.String') LIKE '%{codigo}%'");

                if (!string.IsNullOrEmpty(nome))
                    filtros.Add($"nome LIKE '%{nome}%'");

                if (!string.IsNullOrEmpty(prontuario))
                    filtros.Add($"prontuario LIKE '%{prontuario}%'");

                if (!string.IsNullOrEmpty(cpf))
                    filtros.Add($"cpf LIKE '%{cpf}%'");

                if (cmbCargo.SelectedIndex >= 0 && cmbCargo.SelectedItem != null)
                {
                    string cargo = cmbCargo.SelectedItem.ToString().Replace("'", "''");
                    filtros.Add($"cargo = '{cargo}'");
                }

                if (cbStatusUsuario.SelectedIndex >= 0 && cbStatusUsuario.SelectedItem != null)
                {
                    string status = cbStatusUsuario.SelectedItem.ToString().Replace("'", "''");
                    filtros.Add($"statusUsuario = '{status}'");
                }
                dt.DefaultView.RowFilter = string.Join(" AND ", filtros);
                btnCancelar.Enabled = filtros.Count > 0 || UsuarioCarregado;
            }
        }
        private void CamposFiltro_Changed(object sender, EventArgs e)
        {
            FiltrarGrid();
        }
    }
}