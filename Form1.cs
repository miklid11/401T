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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void mnuCalculadora_Click(object sender, EventArgs e)
        {
            FormCalculadora frm = new FormCalculadora();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuConvertidor_Click(object sender, EventArgs e)
        {
            FormConvertidor frm = new FormConvertidor();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    
}
