using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laundrly
{
    public partial class Form7 : Form
    {
        int idcus = 0;

        DataClassesDataContext dcdc = new DataClassesDataContext();
        public Form7()
        {
            InitializeComponent();
        }

        private void tbPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                var a = dcdc.Customers.Where(x => x.PhoneNumber == tbPhone.Text).FirstOrDefault();

                if (a != null)
                {
                    var b = dcdc.PrepaidPackages.Where(x => x.IdCustomer == a.Id && x.CompletedDateTime == null).FirstOrDefault();

                    if (b != null)
                    {
                        check.Enabled = false;
                    }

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

        private void Form7_Load(object sender, EventArgs e)
        {
            
            tbS(false);
            loadcb();
            cbService.Text = "";
            tbPiece.Text = string.Empty;
            totalpay.Text = 0.ToString("C");
            time.Text = DateTime.Now.ToString("dd-MMM-yy hh:mm:ss");
            timer1.Start();
            check.Enabled = false;
            check.Checked = false;
        }
        private void loadcb()
        {
            cbService.Items.Clear();

            cbService.DataSource = dcdc.Services;
            cbService.ValueMember = "Id";
            cbService.DisplayMember = "Name";
        }
        private void tbS (bool a)
        {
            cbService.Enabled = a;
            tbPiece.Enabled = a;
            numUnit.Enabled = a;
            btnAdd.Enabled = a;
            btnSubmit.Enabled = a;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                var d = dcdc.Packages.Where(x => x.IdService == cbService.SelectedIndex + 1).FirstOrDefault();

                int sub = check.Checked == true ? 0 : Convert.ToInt32(tbPiece.Text) * Convert.ToInt32(numUnit.Value);

                string c = d == null ? null : d.IdService.ToString();
                string a = d == null ? null : cbService.Text;

                Dgv.Rows.Add(int.Parse(cbService.SelectedValue.ToString()), cbService.Text, c, a, tbPiece.Text, numUnit.Value, sub);
                
                
            }
        }
        
        private bool validate()
        {
            var a = dcdc.Services.Where(x => x.Name == cbService.Text).FirstOrDefault();

            if (tbPiece.Text == string.Empty || numUnit.Value == 0 || cbService.Text == "")
            {
                MessageBox.Show("All must be filled");
                return false;   
            }
            else if (a == null)
            {
                MessageBox.Show("please Select a service");
                return false;
            }
            else
            {
                return true;

            }

        }

        private void cbService_SelectedValueChanged(object sender, EventArgs e)
        {
            int a = dcdc.Services.Where(x => x.Name.Equals(cbService.Text)).Select(x => x.PriceUnit).FirstOrDefault();

            tbPiece.Text = a.ToString();

            var c = dcdc.Packages.Where(x => x.IdService == cbService.SelectedIndex + 1).FirstOrDefault();

            if (c != null)
            {
                
                check.Enabled = true;
                check.Checked = true;
            }
            else
            {
                check.Enabled = false;
                check.Checked = false;
            }

        }

        private void check_CheckedChanged(object sender, EventArgs e)
        {
            //if (check.Checked)
            //{
            //    numUnit.Value = dcdc.Packages.
            //}
            //else
            //{
            //     numUnit.Value = 0;
            //}
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Dgv.Columns[e.ColumnIndex].Name == "del")
            {
                Dgv.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void Dgv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            loadtotal();
        }

        private void loadtotal()
        {
            int Total = 0;
            for (int i = 0; i < Dgv.RowCount; i++)
            {
                Total = Total + Convert.ToInt32(Dgv.Rows[i].Cells[6].Value);
                totalpay.Text = Total.ToString("C");
            }
        }
        private void Dgv_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            loadtotal();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time.Text = DateTime.Now.ToString("dd-MMM-yy hh:mm:ss");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Dgv.RowCount > 0)
            {
                HeaderDeposit h = new HeaderDeposit();
                h.IdCustomer = idcus;
                h.IdEmployee = Class.id;
                h.TransactionDateTime = DateTime.Now;
                h.CompleteEstimationDateTime = null;
                dcdc.HeaderDeposits.InsertOnSubmit(h);
                dcdc.SubmitChanges();

                for (int i = 0; i < Dgv.RowCount; i++)
                {
                    DetailDeposit d = new DetailDeposit();
                    d.IdDeposit = h.Id;
                    d.IdService = Convert.ToInt32(Dgv.Rows[i].Cells[0].Value);
                    if (check.Checked)
                    {
                        d.IdPrepaidPackage = Convert.ToInt32(Dgv.Rows[i].Cells[2].Value);
                    }
                    d.PriceUnit = Convert.ToInt32(Dgv.Rows[i].Cells[4].Value);
                    d.TotalUnit = Convert.ToInt32(Dgv.Rows[i].Cells[5].Value);

                    dcdc.DetailDeposits.InsertOnSubmit(d);
                    dcdc.SubmitChanges();
                }
                MessageBox.Show("Success");

            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 f = new Form6();
            f.ShowDialog();
        }
    }
}
