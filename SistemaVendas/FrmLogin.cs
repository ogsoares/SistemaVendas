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

        private bool LoginValido()
        {
            return txtLogin.Text == "admin" && txtSenha.Text == "admin";
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (LoginValido())
            {
                if (this.MdiParent is FrmPrincipal principal)
                {
                    principal.menuStrip1.Enabled = true;
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Login ou Senha Inválidos.", "Erro de Autenticação", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

