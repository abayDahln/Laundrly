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
    public partial class Form1 : Form
    {
        DataClassesDataContext dcdc = new DataClassesDataContext(); 
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var a = dcdc.Employees.Where(x => x.Email == tbEmail.Text && x.Password == tbPass.Text).FirstOrDefault();

            if (a != null)
            {
                Class.job = a.IdJob;
                Class.id = a.Id;
                Form2 d = new Form2();
                d.Show();
                this.Hide();


            }
            else
            {
                MessageBox.Show("Please Try Again, Your Data is not Valid!");
            }
        }
    }
}
