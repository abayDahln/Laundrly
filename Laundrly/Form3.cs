using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laundrly
{
    public partial class Form3 : Form
    {
        bool status;
        DataClassesDataContext dcdc = new DataClassesDataContext();
        int s = -1;
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            tbId.Enabled = false;
            tbS(false);
            btnS(false);

            loaddgv();
            loadcb();
            cbJob.Text = "";
        }
        private void loadcb()
        {
            cbJob.Items.Clear();

            cbJob.DataSource = dcdc.Jobs;
            cbJob.ValueMember = "Id";
            cbJob.DisplayMember = "Name";
        }
        private void tbS(bool a)
        {
            tbName.Enabled = a;
            tbEmail.Enabled = a;
            tbPhone.Enabled = a;
            tbAddress.Enabled = a;
            dateBirth.Enabled = a;
            cbJob.Enabled = a;
            numSal.Enabled = a;
            tbPw.Enabled = a;
            tbCpw.Enabled = a;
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
            tbEmail.Clear();
            tbPhone.Clear();
            tbAddress.Clear();
            dateBirth.Value = DateTime.Now;
            cbJob.Text = "";
            numSal.Value = 0;
            tbPw.Clear();
            tbCpw.Clear();
        }


        private void loaddgv()
        {
            var q = dcdc.Employees.Where(x => x.Name.Contains(tbSearch.Text)|| x.Email.Contains(tbSearch.Text) || x.PhoneNumber.Contains(tbSearch.Text)).Select(x => new
            {
                x.Id,
                x.Name,
                x.Email,
                x.PhoneNumber,
                x.Address,
                x.DateofBirth,
                job = x.Job.Name,
                salary = Convert.ToInt32(x.Salary),
            }).ToList();

            Dgv.DataSource = q.ToList();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            s = e.RowIndex;

            if (s != -1)
            {
                tbId.Text = Dgv.Rows[s].Cells[0].Value.ToString();
                tbName.Text = Dgv.Rows[s].Cells[1].Value.ToString();
                tbEmail.Text = Dgv.Rows[s].Cells[2].Value.ToString();
                tbPhone.Text = Dgv.Rows[s].Cells[3].Value.ToString();
                tbAddress.Text = Dgv.Rows[s].Cells[4].Value.ToString();
                dateBirth.Value = Convert.ToDateTime(Dgv.Rows[s].Cells[5].Value);
                cbJob.Text = Dgv.Rows[s].Cells[6].Value.ToString();
                numSal.Value = Convert.ToInt64(Dgv.Rows[s].Cells[7].Value);
                tbPw.Text = dcdc.Employees.Where(x => x.Id.Equals(tbId.Text)).Select(x => x.Password).FirstOrDefault(); 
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
                DialogResult d = MessageBox.Show("Are You sure to delete this?", "Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
                if (d == DialogResult.Yes)
                {
                    Employee em = dcdc.Employees.Where(x => x.Id.Equals(tbId.Text)).FirstOrDefault();
                    dcdc.Employees.DeleteOnSubmit(em);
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
                    Employee em = new Employee();
                    em.Name = tbName.Text;
                    em.Email = tbEmail.Text;
                    em.PhoneNumber = tbPhone.Text;
                    em.Address = tbAddress.Text;
                    em.DateofBirth = dateBirth.Value;
                    em.IdJob = cbJob.SelectedIndex + 1;
                    em.Salary = numSal.Value;
                    em.Password = tbPw.Text;
                    dcdc.Employees.InsertOnSubmit(em);
                    dcdc.SubmitChanges();
                    MessageBox.Show("Insert success");
                }
                else
                {
                    Employee em = dcdc.Employees.Where(x => x.Id.Equals(tbId.Text)).FirstOrDefault();
                    em.Name = tbName.Text;
                    em.Email = tbEmail.Text;
                    em.PhoneNumber = tbPhone.Text;
                    em.Address = tbAddress.Text;
                    em.DateofBirth = dateBirth.Value;
                    em.IdJob = cbJob.SelectedIndex + 1;
                    em.Salary = numSal.Value;
                    em.Password = tbPw.Text;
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
            Regex email = new Regex(@"^+.+@.+\..+$");
            Regex phone = new Regex(@"^\+\s*[\d\s]+$");

            if (tbName.Text == string.Empty || tbEmail.Text == string.Empty || tbPhone.Text == string.Empty || tbAddress.Text == string.Empty || cbJob.Text == "" || tbPw.Text == string.Empty || tbCpw.Text == string.Empty)
            {
                MessageBox.Show("All must be fiiled");
                return false;
            }
            else if (cbJob.Text != "Cashier" && cbJob.Text != "Laundress")
            {
                MessageBox.Show("Select the role");
                return false;
            }
            else if (!email.IsMatch(tbEmail.Text))
            {
                MessageBox.Show("Invalid email");
                return false;
            }
            else if (!phone.IsMatch(tbPhone.Text))
            {
                MessageBox.Show("Phone number must be start with + and another with digit");
                return false;
            }
            else if (tbPw.Text != tbCpw.Text)
            {
                MessageBox.Show("Password and Confirm Password must be same");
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
