using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laundrly
{
    public partial class Form4 : Form
    {
        DataClassesDataContext dcdc = new DataClassesDataContext();
        int s = -1;
        bool status;
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            tbId.Enabled = false;
            loadcb1();
            loadcb2();
            loaddgv();
            tbS(false);
            btnS(false);
            tbC();
        }

        private void loadcb1()
        {
            cbCategory.Items.Clear();

            cbCategory.DataSource = dcdc.Categories;
            cbCategory.ValueMember = "Id";
            cbCategory.DisplayMember = "Name";
        }
        private void loadcb2()
        {
            cbUnit.Items.Clear();

            cbUnit.DataSource = dcdc.Units;
            cbUnit.ValueMember = "Id";
            cbUnit.DisplayMember = "Name";
        }
        private void tbS(bool a)
        {
            tbName.Enabled = a;
            cbCategory.Enabled = a;
            cbUnit.Enabled = a;
            numEstimation.Enabled = a;
            numPrice.Enabled = a;
           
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
            tbName.Clear();
            cbCategory.Text = "";
            cbUnit.Text = "";
            numEstimation.Value = 0;
            numPrice.Value = 0;
        }


        private void loaddgv()
        {
            var q = dcdc.Services.Where(x => x.Name.Contains(tbSearch.Text) || x.Category.Name.Contains(tbSearch.Text) || x.Unit.Name.Contains(tbSearch.Text) || x.PriceUnit.ToString().Contains(tbSearch.Text)).Select(x => new
            {
                x.Id,
                x.Name,
                category = x.Category.Name,
                unit = x.Unit.Name,
                x.PriceUnit,
                x.EstimationDuration,
            }).ToList();

            Dgv.DataSource = q.ToList();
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
                    Service em = dcdc.Services.Where(x => x.Id.Equals(tbId.Text)).FirstOrDefault();
                    dcdc.Services.DeleteOnSubmit(em);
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

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            s = e.RowIndex;

            if (s != -1)
            {
                tbId.Text = Dgv.Rows[s].Cells[0].Value.ToString();
                tbName.Text = Dgv.Rows[s].Cells[1].Value.ToString();
                cbCategory.Text = Dgv.Rows[s].Cells[2].Value.ToString();
                cbUnit.Text = Dgv.Rows[s].Cells[3].Value.ToString();
                numPrice.Value = Convert.ToInt32(Dgv.Rows[s].Cells[4].Value);
                numEstimation.Value = Convert.ToInt32(Dgv.Rows[s].Cells[5].Value);

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            tbC();
            tbS(false);
            btnS(false);
            s = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (status)
                {
                    Service em = new Service();
                    em.Name = tbName.Text;
                    em.IdCategory = cbCategory.SelectedIndex + 1;
                    em.IdUnit = cbUnit.SelectedIndex + 1;
                    em.PriceUnit = Convert.ToInt32(numPrice.Value);
                    em.EstimationDuration = Convert.ToInt32(numEstimation.Value);
                    dcdc.Services.InsertOnSubmit(em);
                    dcdc.SubmitChanges();
                    MessageBox.Show("Insert success");
                }
                else
                {
                    Service em = dcdc.Services.Where(x => x.Id.Equals(tbId.Text)).FirstOrDefault();
                    em.Name = tbName.Text;
                    em.IdCategory = cbCategory.SelectedIndex + 1;
                    em.IdUnit = cbUnit.SelectedIndex + 1;
                    em.PriceUnit = Convert.ToInt32(numPrice.Value);
                    em.EstimationDuration = Convert.ToInt32(numEstimation.Value);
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
            var a = dcdc.Units.Where(x => x.Name == cbUnit.Text).FirstOrDefault();
            var b = dcdc.Categories.Where(x => x.Name == cbCategory.Text).FirstOrDefault();


            if (tbName.Text == string.Empty || cbCategory.Text == "" || cbUnit.Text == "")
            {
                MessageBox.Show("All must be fiiled");
                return false;
            }
            else if (b == null)
            {
                MessageBox.Show("please select a category");
                return false;
            }
            else if (a == null)
            {
                MessageBox.Show("please select a unit");
                return false;
            }
            else
            {
                return true;
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            loaddgv();
        }
    }
}
