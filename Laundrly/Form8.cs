using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Laundrly
{
    public partial class Form8 : Form
    {
        int idcus;
        DataClassesDataContext dcdc = new DataClassesDataContext();
        int idser;
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            loadDgv();
            loadPackage();
        }
        private void loadDgv()
        {
            var q = dcdc.PrepaidPackages.Where(x => x.Package.Service.Name.Contains(tbsearch.Text) || x.Customer.Name.Contains(tbsearch.Text)).Select(x => new
            {
                PrepaidPackageId = x.Id,
                Customer = x.Customer.Name,
                PackageName = x.Package.Service.Name,
                x.Price
            });

            Dgv.DataSource = q.ToList();
        }

        private void loadPackage()
        {
            cbpackage.Items.Clear();
            var q = dcdc.Packages.Select(x => new
            {
                x.Id,
                 service = x.Service.Name + " " + x.TotalUnit + "KG"
            });
            cbpackage.DataSource = q.Select(x => x.service).ToList();
            idser = q.Select(x => x.Id).FirstOrDefault();
        }

        private void tbPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                var a = dcdc.Customers.Where(x => x.PhoneNumber == tbPhone.Text).FirstOrDefault();

                if (a != null)
                {

                    tbS(true);
                    lblName.Text = a.Name;
                    lblAddress.Text = a.Address;
                    idcus = a.Id;
                }
                else
                {
                    MessageBox.Show("Customer Not Found");
                    tbS(false);
                    lblName.Text = "[Name]";
                    lblAddress.Text = "[Address]";
                    idcus = 0;
                }
            }
        }
        private void tbS(bool a)
        {
            cbpackage.Enabled = a;
            btnAdd.Enabled = a;
        }
        public bool validate()
        {
            if (cbpackage.Text == "" || numUnit.Value == 0)
            {
                MessageBox.Show("All must be filled");
                return false;
            }
            else
            {
                return true;

            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                PrepaidPackage pp = new PrepaidPackage();
                pp.IdCustomer = idcus;
                pp.IdPackage = cbpackage.SelectedIndex + 1;
                pp.Price = Convert.ToInt32(numUnit.Value);
                pp.StartDateTime = DateTime.Now;
                pp.CompletedDateTime = null;
                dcdc.PrepaidPackages.InsertOnSubmit(pp);
                dcdc.SubmitChanges();
                MessageBox.Show("Submit Success");
                loadDgv();

            }
        }

        private void cbpackage_SelectedValueChanged(object sender, EventArgs e)
        {

            var b = dcdc.Packages.Where(x => cbpackage.Text == x.Service.Name + " " + x.TotalUnit + "KG").Select(x => x.Price).FirstOrDefault();

            numUnit.Value = b;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 f = new Form6();
            f.ShowDialog();
        }

        private void tbsearch_TextChanged(object sender, EventArgs e)
        {
            loadDgv();
        }
    }
}