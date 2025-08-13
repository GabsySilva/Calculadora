using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora2
{
    public partial class formCalculadora : Form
    {
        public formCalculadora()
        {
            InitializeComponent();
        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            lblValor.Text = (float.Parse(txtBox1.Text) + float.Parse(txtBox2.Text)).ToString();
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            lblValor.Text = (float.Parse(txtBox1.Text) - float.Parse(txtBox2.Text)).ToString();
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            lblValor.Text = (float.Parse(txtBox1.Text) * float.Parse(txtBox2.Text)).ToString();
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            lblValor.Text = (float.Parse(txtBox1.Text) / float.Parse(txtBox2.Text)).ToString();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtBox1.Text = "";
            txtBox2.Text = "";
            lblValor.Text = "0";

        }
    }
}