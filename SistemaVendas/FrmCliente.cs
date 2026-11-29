using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVendas
{
    public partial class FrmCliente : Form
    {
        public FrmCliente()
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
            txtCodigoCliente.Focus();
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
    }
}
