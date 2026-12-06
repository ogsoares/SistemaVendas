using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmProduto : Form
    {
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
            LimparTexto();
            txtCodigoProduto.Focus();
        }

        private void LimparTexto()
        {
            foreach (Control limpar in Controls)
            {
                if (limpar is TextBox || limpar is MaskedTextBox || limpar is ComboBox)
                {
                    limpar.Text = "";
                }
            }
        }

    //    private enum Rotina
    //    {
    //        Consulta,
    //        Inclusao,
    //        Alteracao
    //    }

    //    private Rotina Modo = Rotina.Consulta;
    //    private bool clienteCarregado = false;
    //    private Cliente clienteAtual = new Cliente();

    //    public Form1()
    //    {
    //        InitializeComponent();
    //    }

    //    private void Form1_Load(object sender, EventArgs e)
    //    {
    //        PrepararConsulta(false);
    //    }

    //    private void PrepararConsulta(bool encontrouCliente)
    //    {
    //        Modo = Rotina.Consulta;
    //        clienteCarregado = encontrouCliente;

    //        grpLocalizar.Enabled = true;
    //        txtLocalizar.Enabled = true;
    //        btnConsultar.Enabled = true;

    //        grpDados.Enabled = true;
    //        DefinirCamposEditaveis(false);

    //        btnNovo.Enabled = true;
    //        btnAlterar.Enabled = encontrouCliente;
    //        btnExcluir.Enabled = encontrouCliente;
    //        btnSalvar.Enabled = false;
    //        btnCancelar.Enabled = false;
    //        btnFechar.Enabled = true;

    //        if (!encontrouCliente)
    //        {
    //            LimparCamposDados();
    //            clienteAtual = new Cliente();
    //        }
    //    }

    //    private void PrepararInclusao()
    //    {
    //        Modo = Rotina.Inclusao;
    //        clienteCarregado = false;
    //        clienteAtual = new Cliente();
    //        LimparCamposDados();

    //        grpLocalizar.Enabled = false;
    //        DefinirCamposEditaveis(true);
    //        txtIdCliente.ReadOnly = true;

    //        btnNovo.Enabled = false;
    //        btnAlterar.Enabled = false;
    //        btnExcluir.Enabled = false;
    //        btnSalvar.Enabled = true;
    //        btnCancelar.Enabled = true;
    //        btnFechar.Enabled = true;

    //        txtNome.Focus();
    //    }

    //    private void PrepararAlteracao()
    //    {
    //        if (!clienteCarregado)
    //            return;

    //        Modo = Rotina.Alteracao;

    //        grpLocalizar.Enabled = false;
    //        DefinirCamposEditaveis(true);
    //        txtIdCliente.ReadOnly = true;

    //        btnNovo.Enabled = false;
    //        btnAlterar.Enabled = false;
    //        btnExcluir.Enabled = false;
    //        btnSalvar.Enabled = true;
    //        btnCancelar.Enabled = true;
    //        btnFechar.Enabled = true;

    //        txtNome.Focus();
    //    }

    //    private void DefinirCamposEditaveis(bool editaveis)
    //    {
    //        txtIdCliente.ReadOnly = true;
    //        txtNome.ReadOnly = !editaveis;
    //        txtEmail.ReadOnly = !editaveis;
    //        txtTelefone.ReadOnly = !editaveis;
    //    }

    //    private void LimparCamposDados()
    //    {
    //        txtIdCliente.Clear();
    //        txtNome.Clear();
    //        txtEmail.Clear();
    //        txtTelefone.Clear();
    //    }

    //    private void ExibirCliente(Cliente cliente)
    //    {
    //        txtIdCliente.Text = cliente.IdCliente.ToString();
    //        txtNome.Text = cliente.Nome;
    //        txtEmail.Text = cliente.Email;
    //        txtTelefone.Text = cliente.Telefone;
    //    }

    //    private Cliente CriarClienteComDadosDoFormulario()
    //    {
    //        Cliente Cl = new Cliente();
    //        Cl.Nome = txtNome.Text.Trim();
    //        Cl.Email = txtEmail.Text.Trim();
    //        Cl.Telefone = txtTelefone.Text.Trim();
    //        return Cl;

    //    }

    //    private bool ValidarCampos()
    //    {
    //        if (string.IsNullOrWhiteSpace(txtNome.Text))
    //        {
    //            MessageBox.Show("Informe o nome do cliente.");
    //            txtNome.Focus();
    //            return false;
    //        }

    //        if (string.IsNullOrWhiteSpace(txtEmail.Text))
    //        {
    //            MessageBox.Show("Informe o e-mail do cliente.");
    //            txtEmail.Focus();
    //            return false;
    //        }

    //        return true;
    //    }

    //    private void btnNovo_Click(object sender, EventArgs e)
    //    {
    //        PrepararInclusao();
    //    }

    //    private void btnAlterar_Click(object sender, EventArgs e)
    //    {
    //        PrepararAlteracao();
    //    }

    //    private void btnSalvar_Click(object sender, EventArgs e)
    //    {
    //        if (!ValidarCampos())
    //            return;

    //        if (Modo == Rotina.Inclusao)
    //        {
    //            Cliente novoCliente = CriarClienteComDadosDoFormulario();

    //            try
    //            {
    //                if (novoCliente.Incluir())
    //                {
    //                    clienteAtual = novoCliente;
    //                    ExibirCliente(clienteAtual);
    //                    txtLocalizar.Text = clienteAtual.IdCliente.ToString();
    //                    PrepararConsulta(true);
    //                    MessageBox.Show("Cliente incluído com sucesso.");
    //                }
    //                else
    //                {
    //                    MessageBox.Show("Não foi possível incluir o cliente.");
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                ExibirErroBanco("incluir", ex);
    //            }
    //        }
    //        else if (Modo == Rotina.Alteracao)
    //        {
    //            if (!clienteCarregado)
    //            {
    //                MessageBox.Show("Consulte um cliente antes de alterá-lo.");
    //                return;
    //            }

    //            Cliente clienteAlterado = CriarClienteComDadosDoFormulario();
    //            clienteAlterado.IdCliente = clienteAtual.IdCliente;

    //            try
    //            {
    //                if (clienteAlterado.Alterar())
    //                {
    //                    clienteAtual = clienteAlterado;
    //                    ExibirCliente(clienteAtual);
    //                    PrepararConsulta(true);
    //                    MessageBox.Show("Cliente alterado com sucesso.");
    //                }
    //                else
    //                {
    //                    MessageBox.Show("Nenhum cliente foi alterado.");
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                ExibirErroBanco("alterar", ex);
    //            }
    //        }
    //        else
    //        {
    //            MessageBox.Show("Inicie uma inclusão ou alteração antes de salvar.");
    //        }
    //    }

    //    private void btnConsultar_Click(object sender, EventArgs e)
    //    {
    //        if (!int.TryParse(txtLocalizar.Text.Trim(), out int idCliente))
    //        {
    //            PrepararConsulta(false);
    //            MessageBox.Show("Digite um código de cliente numérico.");
    //            txtLocalizar.Focus();
    //            txtLocalizar.SelectAll();
    //            return;
    //        }

    //        // Evita manter outro cliente selecionado se esta consulta falhar.
    //        PrepararConsulta(false);

    //        Cliente clienteConsultado = new Cliente();

    //        try
    //        {
    //            if (clienteConsultado.Consultar(idCliente))
    //            {
    //                clienteAtual = clienteConsultado;
    //                ExibirCliente(clienteAtual);
    //                PrepararConsulta(true);
    //                MessageBox.Show("Cliente encontrado.");
    //            }
    //            else
    //            {
    //                PrepararConsulta(false);
    //                MessageBox.Show("Não foi encontrado cliente com esse código.");
    //                txtLocalizar.Focus();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            ExibirErroBanco("consultar", ex);
    //        }
    //    }

    //    private void btnExcluir_Click(object sender, EventArgs e)
    //    {
    //        if (Modo != Rotina.Consulta || !clienteCarregado)
    //        {
    //            MessageBox.Show("Consulte um cliente antes de excluí-lo.");
    //            return;
    //        }

    //        DialogResult resposta = MessageBox.Show(
    //            "Confirma a exclusão deste cliente?\n\n" +
    //            "Código: " + clienteAtual.IdCliente + "\n" +
    //            "Nome: " + clienteAtual.Nome,
    //            "Confirmar exclusão",
    //            MessageBoxButtons.YesNo,
    //            MessageBoxIcon.Warning);

    //        if (resposta != DialogResult.Yes)
    //            return;

    //        try
    //        {
    //            if (clienteAtual.Excluir())
    //            {
    //                MessageBox.Show("Cliente excluído com sucesso.");
    //                PrepararConsulta(false);
    //            }
    //            else
    //            {
    //                MessageBox.Show("O cliente não foi encontrado para exclusão.");
    //                PrepararConsulta(false);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            ExibirErroBanco("excluir", ex);
    //        }
    //    }

    //    private void btnCancelar_Click(object sender, EventArgs e)
    //    {
    //        if (Modo == Rotina.Alteracao && clienteCarregado)
    //        {
    //            ExibirCliente(clienteAtual);
    //            PrepararConsulta(true);
    //        }
    //        else if (Modo == Rotina.Inclusao)
    //        {
    //            PrepararConsulta(false);
    //        }
    //    }

    //    private void ExibirErroBanco(string operacao, Exception ex)
    //    {
    //        MessageBox.Show(
    //            "Erro ao " + operacao + " o cliente:\n" + ex.Message,
    //            "Erro no banco de dados",
    //            MessageBoxButtons.OK,
    //            MessageBoxIcon.Error);
    //    }

    //    private void btnFechar_Click(object sender, EventArgs e)
    //    {
    //        if (MessageBox.Show(
    //                "Confirma fechar o formulário?",
    //                "Fechar",
    //                MessageBoxButtons.YesNo,
    //                MessageBoxIcon.Question) == DialogResult.Yes)
    //        {
    //            Close();
    //        }
    //    }
    //}
}
}
