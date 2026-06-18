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
    public partial class Form6 : Form
    {
        DataClassesDataContext dcdc = new DataClassesDataContext();
        public Form6()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                Customer customer = new Customer();
                customer.Name = tbname.Text;
                customer.Address = tbaddress.Text;
                customer.PhoneNumber = tbphone.Text;
                dcdc.Customers.InsertOnSubmit(customer);
                dcdc.SubmitChanges();
                MessageBox.Show("Add success");
                this.Hide();
            }
        }

        private bool validate()
        {
            var a = dcdc.Customers.Where(x => x.PhoneNumber == tbphone.Text).FirstOrDefault();

            if (tbname.Text ==string.Empty || tbaddress.Text == string.Empty || tbphone.Text == string.Empty)
            {
                MessageBox.Show("All must be filled");
                return false;
            }
            else if (!int.TryParse(tbphone.Text, out _))
            {
                MessageBox.Show("Phone number must be number");
                return false;
            }
            else if (a != null)
            {
                MessageBox.Show("Nomor sudah digunakan");
                return false;

            }
            else
            {
                return true;
            }
        }
    }
}
