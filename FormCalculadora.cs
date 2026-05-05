using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _401T
{
    public partial class FormCalculadora : Form
    {
        double num1 = 0;
        string operacion = "";
        public FormCalculadora()
        {
            InitializeComponent();
        }

        private void btnNumero_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtPantalla.Text += btn.Text;
        }

        private void btnOperacion_Click(object sender, EventArgs e)
        {
            if (txtPantalla.Text == "") return;

            num1 = Convert.ToDouble(txtPantalla.Text);
            operacion = ((Button)sender).Text;
            txtPantalla.Clear();
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (txtPantalla.Text == "") return;

            double num2 = Convert.ToDouble(txtPantalla.Text);
            double resultado = 0;

            switch (operacion)
            {
                case "+": resultado = num1 + num2; break;
                case "-": resultado = num1 - num2; break;
                case "*": resultado = num1 * num2; break;
                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("No dividir entre 0");
                        return;
                    }
                    resultado = num1 / num2;
                    break;
            }
            txtPantalla.Text = resultado.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPantalla.Clear();
            num1 = 0;
            operacion = "";
        }
    }
}
