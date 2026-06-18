using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Laundrly
{
    public partial class Form5 : Form
    {
        DataClassesDataContext dcdc = new DataClassesDataContext();
        int s = -1;
        bool status;
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            tbId.Enabled = false;
            loadcb();
            loaddgv();
            tbS(false);
            btnS(false);
            tbC();
        }
        private void loadcb()
        {
            cbservice.Items.Clear();

            cbservice.DataSource = dcdc.Services;
            cbservice.ValueMember = "Id";
            cbservice.DisplayMember = "Name";
        }
        private void tbS(bool a)
        {
            cbservice.Enabled = a;
            numPrice.Enabled = a;
            numUnit.Enabled = a;

        }
        private void btnS(bool a)
        {
            btnInsert.Enabled = !a;
            btnDelete.Enabled = !a;
            btnUpdate.Enabled = !a;

            btnSave.Enabled = a;
            btnCancel.Enabled = a;

        }

        private void tbC()
        {
            tbId.Clear();
            cbservice.Text = "";
            numUnit.Value = 0;
            numPrice.Value = 0;
        }


        private void loaddgv()
        {
            var q = dcdc.Packages.Where(x => x.Service.Name.Contains(tbSearch.Text) || x.TotalUnit.ToString().Contains(tbSearch.Text) || x.Price.ToString().Contains(tbSearch.Text)).Select(x => new
            {
                PackageId = x.Id,
                ServiceName = x.Service.Name,
                x.TotalUnit,
                x.Price
            }).ToList();

            Dgv.DataSource = q.ToList();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            loaddgv();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            s = e.RowIndex;

            if (s != -1)
            {
                tbId.Text = Dgv.Rows[s].Cells[0].Value.ToString();
                cbservice.Text = Dgv.Rows[s].Cells[1].Value.ToString();
                numUnit.Value = Convert.ToInt32(Dgv.Rows[s].Cells[2].Value);
                numPrice.Value = Convert.ToInt32(Dgv.Rows[s].Cells[3].Value);

            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            tbC();
            btnS(true);
            tbS(true);
            status = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (s != -1)
            {
                btnS(true);
                tbS(true);
                status = false;
            }
            else
            {
                MessageBox.Show("Please Select a row");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (s != -1)
            {
                DialogResult d = MessageBox.Show("Are You sure to delete this?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (d == DialogResult.Yes)
                {
                    Package em = dcdc.Packages.Where(x => x.Id.Equals(tbId.Text)).FirstOrDefault();
                    dcdc.Packages.DeleteOnSubmit(em);
                    dcdc.SubmitChanges();
                    MessageBox.Show("Delete Success");
                    s = -1;
                    tbC();
                    loaddgv();
                }
            }
            else
            {
                MessageBox.Show("Please Select a row");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (status)
                {
                    Package em = new Package();
                    em.IdService = cbservice.SelectedIndex + 1;
                    em.TotalUnit = Convert.ToInt32(numUnit.Value);
                    em.Price = Convert.ToInt32(numPrice.Value);
                    dcdc.Packages.InsertOnSubmit(em);
                    dcdc.SubmitChanges();
                    MessageBox.Show("Insert success");
                }
                else
                {
                    Package em = dcdc.Packages.Where(x => x.Id.Equals(tbId.Text)).FirstOrDefault();
                    em.IdService = cbservice.SelectedIndex + 1;
                    em.TotalUnit = Convert.ToInt32(numUnit.Value);
                    em.Price = Convert.ToInt32(numPrice.Value);
                    dcdc.SubmitChanges();
                    MessageBox.Show("Update success");
                }
            }
            else
            {
                return;
            }
            tbS(false);
            btnS(false);
            tbC();
            loaddgv();
            s = -1;
        }
        private bool validate()
        {
            var a = dcdc.Services.Where(x => x.Name == cbservice.Text).FirstOrDefault();
           
            if (a == null)
            {
                MessageBox.Show("please select a service");
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            tbC();
            tbS(false);
            btnS(false);
            s = -1;
        }
    }
}
