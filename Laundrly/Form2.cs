using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laundrly
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void exiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (Class.job == 1)
            {
                manageToolStripMenuItem.Visible = false;
                transactionToolStripMenuItem.Visible = true;
            }
            else
            {
                manageToolStripMenuItem.Visible = true;
                transactionToolStripMenuItem.Visible = false;
            }
        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.MdiParent = this;
            f.Show();

        }

        private void serviceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.MdiParent = this;
            f.Show();
        }

        private void packageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 f = new Form5();
            f.MdiParent = this;
            f.Show();
        }

        private void tranactionDepositToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 f = new Form7();
            f.MdiParent = this;
            f.Show();
        }

        private void prepaidPackageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form8 f = new Form8();
            f.MdiParent = this;
            f.Show();
        }

        private void viewTransactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form9 f = new Form9();
            f.MdiParent = this;
            f.Show();
        }
    }
}
