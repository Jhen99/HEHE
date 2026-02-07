using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace week12_winform_Foster
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> _accounts = new Dictionary<string, int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtboxName.Text;
            int cash = Convert.ToInt32(txtBoxCash.Text);

            _accounts.Add(name, cash);

            lstboxAcc.Items.Add(name + ": " + cash);

            txtboxName.Clear();
            txtBoxCash.Clear();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            string output = "";
            foreach (var account in _accounts)
            {
                output += account.Key + ": " + account.Value + "\n";
            }

            lblPrintAcct.Text = output;
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact support at 1-1234-6789 for assistance");
        }

        private void accountProblemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please click the link to go to your account page:");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstboxAcc.Items.Remove(lstboxAcc.SelectedIndex);
        }

    }
}
