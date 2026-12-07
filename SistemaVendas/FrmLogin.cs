using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Resize(object sender, EventArgs e)
        {
            CentralizarPainel();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            CentralizarPainel();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string prontuario = txtLogin.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(prontuario))
            {
                MessageBox.Show("Digite seu prontuário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return;
            }

            if (string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Digite sua senha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Focus();
                return;
            }

            try
            {
                Usuario usuario = new Usuario();

                if (usuario.Autenticar(prontuario, senha))
                {
                    if (this.MdiParent is FrmPrincipal principal)
                    {
                        principal.LiberarAcesso();
                    }

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Prontuário ou senha inválidos.", "Falha no Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSenha.Clear();
                    txtSenha.Focus();
                }
            }
            catch (InvalidOperationException exStatus)
            {
                MessageBox.Show(exStatus.Message, "Acesso Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CentralizarPainel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Deseja Realmente Sair do Sistema?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

