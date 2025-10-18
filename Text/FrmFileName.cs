using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Text
{
    public partial class FrmFileName : Form
    {
        public static String SetFileName;
        public FrmFileName()
        {
            InitializeComponent();
        }

        private void FrmFileName_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnOkay1_Click(object sender, EventArgs e)
        {
            SetFileName = txtFileName.Text + "Eliz.txt";
            this.Close();
            MessageBox.Show("DONE");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
