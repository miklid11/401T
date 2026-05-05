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
    public partial class FormConvertidor : Form
    {
        public FormConvertidor()
        {
            InitializeComponent();
        }

        private void FormConvertidor_Load(object sender, EventArgs e)
        {
            cmbOpciones.Items.Add("Metros a centimetros");
            cmbOpciones.Items.Add("Centimetros a metros");
            cmbOpciones.Items.Add("Kilos a gramos");
            cmbOpciones.Items.Add("Gramos a kilos");
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double valor;

            if (!double.TryParse(txtValor.Text, out valor))
            {
                MessageBox.Show("Ingresa un número válido");
                return;
            }

            if (cmbOpciones.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una opción");
                return;
            }

            double resultado = 0;

            switch (cmbOpciones.SelectedItem.ToString())
            {
                case "Metros a centimetros":
                    resultado = valor * 100;
                    break;

                case "Centimetros a metros":
                    resultado = valor / 100;
                    break;

                case "Kilos a gramos":
                    resultado = valor * 1000;
                    break;

                case "Gramos a kilos":
                    resultado = valor / 1000;
                    break;
            }

            lblResultado.Text = "Resultado: " + resultado;
        }
    }
}
