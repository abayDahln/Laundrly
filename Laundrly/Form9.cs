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
    public partial class Form9 : Form
    {
        DataClassesDataContext dcdc = new DataClassesDataContext();
        int s = -1;
        int j = -1;
        public Form9()
        {
            InitializeComponent();
        }

        private void tbsearch_TextChanged(object sender, EventArgs e)
        {
            loadDgv();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            loadDgv();
        }

        private void loadDgv()
        {
            var a = dcdc.HeaderDeposits.Where(x => x.Customer.Name.Contains(tbsearch.Text)).Select(x => new
            {
                x.Id,
                x.IdCustomer,
                CustomerName = x.Customer.Name,
                EmployeeName = x.Employee.Name,
                x.TransactionDateTime,
                x.CompleteEstimationDateTime,
            }).ToList();

            DgvAtas.Rows.Clear();
            foreach (var i in a)
            {
                DgvAtas.Rows.Add(i.Id, i.IdCustomer, i.CustomerName, i.EmployeeName, i.TransactionDateTime.ToString("MM/dd/yyyy HH:mm:ss"), i.CompleteEstimationDateTime?.ToString("MM/dd/yyyy HH:mm:ss"));
            }
        }

        private void DgvAtas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            s = e.RowIndex;
            if (s != -1)
            {
                var a = dcdc.DetailDeposits.Where(x => x.IdDeposit == Convert.ToInt32(DgvAtas.Rows[s].Cells[0].Value) && x.CompletedDateTime == null);
                DgvBawah.Rows.Clear();
                foreach (var b in a)
                {
                    DgvBawah.Rows.Add(b.Id, b.Service.Name, b.IdPrepaidPackage, b.PriceUnit, b.TotalUnit, b.CompletedDateTime, "");
                }
            }
        }

        private void DgvBawah_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            j = e.RowIndex;

            if (j != -1)
            {
                if (DgvBawah.Columns[e.ColumnIndex].Name == "act")
                {
                    DetailDeposit hd = dcdc.DetailDeposits.Where(x => x.Id.Equals(DgvBawah.Rows[j].Cells[0].Value)).FirstOrDefault();
                    hd.CompletedDateTime = DateTime.Now;
                    dcdc.SubmitChanges();
                    DgvBawah.Rows.RemoveAt(j);
                    MessageBox.Show("Complete");
                    loadDgv();
                }
            }
        }
    }
}
