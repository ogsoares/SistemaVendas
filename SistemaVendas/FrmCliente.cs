using Microsoft.Data.SqlClient;
using SistemaVendas;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmCliente : Form
    {
        private enum Rotina
        {
            Consulta,
            Inclusao,
            Alteracao
        }

        private Rotina Modo = Rotina.Consulta;
        private bool ClienteCarregado = false;
        private bool preenchendoCampos = false;
        private Cliente ClienteAtual = new Cliente();

        private static readonly HttpClient httpClient = new HttpClient();

        public FrmCliente()
        {
            InitializeComponent();
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {
            CarregarCombos();
            PrepararConsulta(false);
            AtualizarGrid();
        }

        private void FrmCliente_Shown(object sender, EventArgs e)
        {
            preenchendoCampos = true;
            try
            {
                dtgCliente.ClearSelection();
                dtgCliente.CurrentCell = null;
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
                string[] estados = {
                    "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
                    "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN",
                    "RS", "RO", "RR", "SC", "SP", "SE", "TO"
                };

                cmbRG.Items.Clear();
                cmbRG.Items.AddRange(estados);
                cmbRG.SelectedIndex = -1;

                cmbUF.Items.Clear();
                cmbUF.Items.AddRange(estados);
                cmbUF.SelectedIndex = -1;

                cmbStatusCliente.Items.Clear();

                cmbStatusCliente.Items.AddRange(new object[] { "Ativo", "Inativo", "Bloqueado" });
                cmbStatusCliente.SelectedIndex = -1;
            }
            finally
            {
                preenchendoCampos = false;
            }
        }

        private async void mtxtCEP_Leave(object sender, EventArgs e)
        {
            // Só busca CEP se estiver cadastrando ou alterando
            if (Modo == Rotina.Consulta)
                return;

            string cepLimpo = Regex.Replace(mtxtCEP.Text, @"[^\d]", "");

            if (cepLimpo.Length != 8)
                return;

            await BuscarEnderecoPorCepAsync(cepLimpo);
        }

        private async Task BuscarEnderecoPorCepAsync(string cep)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                string url = $"https://viacep.com.br/ws/{cep}/json/";
                string json = await httpClient.GetStringAsync(url);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("erro", out _))
                    {
                        MessageBox.Show("CEP não encontrado.", "Busca de CEP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    txtRua.Text = root.GetProperty("logradouro").GetString() ?? "";
                    txtBairro.Text = root.GetProperty("bairro").GetString() ?? "";
                    txtCidade.Text = root.GetProperty("localidade").GetString() ?? "";

                    string uf = root.GetProperty("uf").GetString();
                    if (!string.IsNullOrEmpty(uf))
                    {
                        cmbUF.SelectedItem = uf;
                    }

                    txtNumero.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível consultar o CEP automaticamente:\n" + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void txtCredito_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCredito_TextChanged(object sender, EventArgs e)
        {
            txtCredito.TextChanged -= txtCredito_TextChanged;

            try
            {
                string apenasNumeros = new string(txtCredito.Text.Where(char.IsDigit).ToArray());

                if (string.IsNullOrEmpty(apenasNumeros) || long.Parse(apenasNumeros) == 0)
                {
                    txtCredito.Text = "";
                }
                else
                {
                    decimal valor = decimal.Parse(apenasNumeros) / 100m;
                    txtCredito.Text = valor.ToString("N2");
                    txtCredito.SelectionStart = txtCredito.Text.Length;
                }
            }
            finally
            {
                txtCredito.TextChanged += txtCredito_TextChanged;
            }

            FiltrarGrid();
        }

        private decimal ObterCreditoDigitado()
        {
            if (decimal.TryParse(txtCredito.Text, out decimal valor))
                return valor;

            return 0m;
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
                Cliente novoCliente = CriarClienteComDadosDoFormulario();

                try
                {
                    if (novoCliente.Incluir())
                    {
                        ClienteAtual = novoCliente;
                        preenchendoCampos = true;
                        ExibirCliente(ClienteAtual);
                        PrepararConsulta(true);
                        preenchendoCampos = false;

                        MessageBox.Show("Cliente Incluído Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Não Foi Possível Incluir o Cliente.");
                    }
                }
                catch (Exception ex)
                {
                    ExibirErroBanco("incluir", ex);
                }
            }
            else if (Modo == Rotina.Alteracao)
            {
                if (!ClienteCarregado)
                {
                    MessageBox.Show("Selecione Um Cliente Antes de Alterá-lo.");
                    return;
                }

                Cliente clienteAlterado = CriarClienteComDadosDoFormulario();
                clienteAlterado.IdCliente = ClienteAtual.IdCliente;

                try
                {
                    if (clienteAlterado.Alterar())
                    {
                        ClienteAtual = clienteAlterado;
                        preenchendoCampos = true;
                        ExibirCliente(ClienteAtual);
                        PrepararConsulta(true);
                        preenchendoCampos = false;

                        MessageBox.Show("Cliente Alterado Com Sucesso.");
                        AtualizarGrid();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum Cliente Foi Alterado.");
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
            if (Modo != Rotina.Consulta || !ClienteCarregado)
            {
                MessageBox.Show("Selecione Um Cliente Antes de Excluí-lo.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
            "Confirma a Exclusão Deste Cliente?\n\n" +
            "Código: " + ClienteAtual.IdCliente + "\n" +
            "Nome: " + ClienteAtual.Nome + "\n\n" +
            "(As vendas já realizadas por este cliente serão mantidas no histórico de faturamento).",
            "Confirmar exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                if (ClienteAtual.Excluir())
                {
                    MessageBox.Show("Cliente Excluído Com Sucesso.");
                    PrepararConsulta(false);
                    AtualizarGrid();
                }
                else
                {
                    MessageBox.Show("O Cliente Não Foi Encontrado Para Exclusão.");
                    PrepararConsulta(false);
                }
            }
            catch (Exception ex)
            {
                ExibirErroBanco("excluir", ex);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            preenchendoCampos = true;
            try
            {
                if (Modo == Rotina.Alteracao && ClienteCarregado)
                {
                    ExibirCliente(ClienteAtual);
                    PrepararConsulta(true);
                }
                else
                {
                    PrepararConsulta(false);
                    if (dtgCliente.DataSource is DataTable dt)
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                    dtgCliente.ClearSelection();
                    dtgCliente.CurrentCell = null;
                }
            }
            finally
            {
                preenchendoCampos = false;
            }
        }
        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void PrepararConsulta(bool encontrouCliente)
        {
            Modo = Rotina.Consulta;
            ClienteCarregado = encontrouCliente;
            DefinirCamposEditaveis(true);
            txtCodigoCliente.ReadOnly = false;
            btnNovo.Enabled = true;
            btnAlterar.Enabled = encontrouCliente;
            btnExcluir.Enabled = encontrouCliente;
            btnSalvar.Enabled = false;
            btnCancelar.Enabled = encontrouCliente;
            btnFechar.Enabled = true;
            if (!encontrouCliente)
            {
                LimparCamposDados();
                ClienteAtual = new Cliente();
            }
        }
        private void PrepararInclusao()
        {
            Modo = Rotina.Inclusao;
            ClienteCarregado = false;
            ClienteAtual = new Cliente();
            LimparCamposDados();
            DefinirCamposEditaveis(true);
            txtCodigoCliente.ReadOnly = true;
            cmbStatusCliente.SelectedIndex = 0;
            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;
            txtNomeCliente.Focus();
        }
        private void PrepararAlteracao()
        {
            if (!ClienteCarregado)
                return;
            Modo = Rotina.Alteracao;
            DefinirCamposEditaveis(true);
            txtCodigoCliente.ReadOnly = true;
            btnNovo.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnSalvar.Enabled = true;
            btnCancelar.Enabled = true;
            btnFechar.Enabled = true;
            txtNomeCliente.Focus();
        }
        private void DefinirCamposEditaveis(bool editaveis)
        {
            txtCodigoCliente.ReadOnly = !editaveis;
            txtNomeCliente.ReadOnly = !editaveis;
            mtxtCpfCliente.ReadOnly = !editaveis;
            mtxtRgCliente.ReadOnly = !editaveis;
            cmbRG.Enabled = editaveis;
            mtxtTelefone.ReadOnly = !editaveis;
            txtCredito.ReadOnly = !editaveis;
            cmbStatusCliente.Enabled = editaveis;
            mtxtCEP.ReadOnly = !editaveis;
            txtCidade.ReadOnly = !editaveis;
            cmbUF.Enabled = editaveis;
            txtBairro.ReadOnly = !editaveis;
            txtRua.ReadOnly = !editaveis;
            txtNumero.ReadOnly = !editaveis;
            txtComplemento.ReadOnly = !editaveis;
        }
        private void LimparCamposDados()
        {
            txtCodigoCliente.Clear();
            txtNomeCliente.Clear();
            mtxtCpfCliente.Clear();
            mtxtRgCliente.Clear();
            cmbRG.SelectedIndex = -1;
            mtxtTelefone.Clear();
            txtCredito.Clear();
            cmbStatusCliente.SelectedIndex = -1;
            mtxtCEP.Clear();
            txtCidade.Clear();
            cmbUF.SelectedIndex = -1;
            txtBairro.Clear();
            txtRua.Clear();
            txtNumero.Clear();
            txtComplemento.Clear();
        }
        private void ExibirCliente(Cliente cli)
        {
            txtCodigoCliente.Text = cli.IdCliente.ToString();
            txtNomeCliente.Text = cli.Nome;
            mtxtCpfCliente.Text = cli.Cpf;
            mtxtRgCliente.Text = cli.Rg;
            cmbRG.SelectedItem = string.IsNullOrWhiteSpace(cli.UfRg) ? null : cli.UfRg;
            mtxtTelefone.Text = cli.Telefone;
            txtCredito.Text = cli.Credito > 0 ? cli.Credito.ToString("N2") : "";
            cmbStatusCliente.SelectedItem = cli.StatusCliente;
            mtxtCEP.Text = cli.Cep;
            txtCidade.Text = cli.Cidade;
            cmbUF.SelectedItem = string.IsNullOrWhiteSpace(cli.Uf) ? null : cli.Uf;
            txtBairro.Text = cli.Bairro;
            txtRua.Text = cli.Rua;
            txtNumero.Text = cli.Numero;
            txtComplemento.Text = cli.Complemento;
        }
        private Cliente CriarClienteComDadosDoFormulario()
        {
            string cpfLimpo = Regex.Replace(mtxtCpfCliente.Text, @"[^\d]", "");
            string rgLimpo = Regex.Replace(mtxtRgCliente.Text, @"[^\w]", "");
            string telLimpo = Regex.Replace(mtxtTelefone.Text, @"[^\d]", "");
            string cepLimpo = Regex.Replace(mtxtCEP.Text, @"[^\d]", "");

            string cepFormatado = cepLimpo.Length == 8 ? cepLimpo.Insert(5, "-") : "";
            return new Cliente
            {
                Nome = txtNomeCliente.Text.Trim(),
                Cpf = cpfLimpo,
                Rg = rgLimpo,
                UfRg = cmbRG.SelectedItem?.ToString() ?? "",
                Telefone = telLimpo,
                Credito = ObterCreditoDigitado(),
                StatusCliente = cmbStatusCliente.SelectedItem.ToString(),
                Cep = cepFormatado,
                Cidade = txtCidade.Text.Trim(),
                Uf = cmbUF.SelectedItem?.ToString() ?? "",
                Bairro = txtBairro.Text.Trim(),
                Rua = txtRua.Text.Trim(),
                Numero = txtNumero.Text.Trim(),
                Complemento = txtComplemento.Text.Trim()
            };
        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNomeCliente.Text))
            {
                MessageBox.Show("Informe o Nome do Cliente.");
                txtNomeCliente.Focus();
                return false;
            }
            if (!Rotinas.ValidaCPF(mtxtCpfCliente.Text))
            {
                MessageBox.Show("CPF inválido. Verifique os números digitados.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtCpfCliente.Focus();
                return false;
            }
            if (cmbStatusCliente.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione o Status do Cliente.");
                cmbStatusCliente.Focus();
                return false;
            }
            return true;
        }
        private void AtualizarGrid()
        {
            preenchendoCampos = true;
            try
            {
                Cliente cli = new Cliente();
                dtgCliente.AutoGenerateColumns = false;
                dtgCliente.DataSource = cli.ListarTodos();
                dtgCliente.ClearSelection();
                dtgCliente.CurrentCell = null;
            }
            finally
            {
                preenchendoCampos = false;
            }
        }
        private void dtgCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Modo != Rotina.Consulta || preenchendoCampos)
                return;
            if (e.RowIndex < 0)
                return;
            preenchendoCampos = true;
            try
            {
                if (dtgCliente.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
                {
                    ClienteAtual = new Cliente
                    {
                        IdCliente = Convert.ToInt32(drv["idCliente"]),
                        Nome = drv["nome"].ToString(),
                        Cpf = drv["cpf"].ToString().Trim(),
                        Rg = drv["rg"] == DBNull.Value ? "" : drv["rg"].ToString().Trim(),
                        UfRg = drv["uf_rg"] == DBNull.Value ? "" : drv["uf_rg"].ToString().Trim(),
                        Rua = drv["rua"] == DBNull.Value ? "" : drv["rua"].ToString(),
                        Numero = drv["numero"] == DBNull.Value ? "" : drv["numero"].ToString(),
                        Complemento = drv["complemento"] == DBNull.Value ? "" : drv["complemento"].ToString(),
                        Bairro = drv["bairro"] == DBNull.Value ? "" : drv["bairro"].ToString(),
                        Cidade = drv["cidade"] == DBNull.Value ? "" : drv["cidade"].ToString(),
                        Cep = drv["cep"] == DBNull.Value ? "" : drv["cep"].ToString().Trim(),
                        Uf = drv["uf"] == DBNull.Value ? "" : drv["uf"].ToString().Trim(),
                        Telefone = drv["telefone"] == DBNull.Value ? "" : drv["telefone"].ToString().Trim(),
                        StatusCliente = drv["statusCliente"].ToString(),
                        Credito = Convert.ToDecimal(drv["credito"])
                    };
                    ExibirCliente(ClienteAtual);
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
        private void FiltrarGrid()
        {
            if (Modo != Rotina.Consulta || preenchendoCampos)
                return;
            if (dtgCliente.DataSource is DataTable dt)
            {
                List<string> filtros = new List<string>();
                string codigo = txtCodigoCliente.Text.Trim().Replace("'", "''");
                string nome = txtNomeCliente.Text.Trim().Replace("'", "''");
                string cpf = Regex.Replace(mtxtCpfCliente.Text, @"[^\d]", "");
                string cidade = txtCidade.Text.Trim().Replace("'", "''");
                
                if (!string.IsNullOrEmpty(codigo))
                    filtros.Add($"CONVERT(idCliente, 'System.String') LIKE '%{codigo}%'");
                
                if (!string.IsNullOrEmpty(nome))
                    filtros.Add($"nome LIKE '%{nome}%'");
                
                if (!string.IsNullOrEmpty(cpf))
                    filtros.Add($"cpf LIKE '%{cpf}%'");
                
                if (!string.IsNullOrEmpty(cidade))
                    filtros.Add($"cidade LIKE '%{cidade}%'");
                
                if (cmbUF.SelectedIndex >= 0 && cmbUF.SelectedItem != null)
                    filtros.Add($"uf = '{cmbUF.SelectedItem}'");
                
                if (cmbStatusCliente.SelectedIndex >= 0 && cmbStatusCliente.SelectedItem != null)
                    filtros.Add($"statusCliente = '{cmbStatusCliente.SelectedItem}'");
                
                if (!string.IsNullOrEmpty(txtCredito.Text))
                {
                    string creditoFiltro = txtCredito.Text.Replace(".", "").Replace(",", ".");
                    filtros.Add($"CONVERT(credito, 'System.String') LIKE '%{creditoFiltro}%'");
                }
                dt.DefaultView.RowFilter = string.Join(" AND ", filtros);
                btnCancelar.Enabled = filtros.Count > 0 || ClienteCarregado;
            }
        }
        private void CamposFiltro_Changed(object sender, EventArgs e)
        {
            FiltrarGrid();
        }
        private void ExibirErroBanco(string operacao, Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    MessageBox.Show("Já existe um cliente cadastrado com este CPF.", "CPF Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (sqlEx.Number == 547)
                {
                    MessageBox.Show("Não é possível excluir este cliente pois ele já possui vendas vinculadas.", "Registro em Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            MessageBox.Show("Erro ao " + operacao + " o cliente:\n" + ex.Message, "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
