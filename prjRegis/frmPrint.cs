using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prjRegis
{
    public partial class frmPrint : Form
    {
        string filter;
        public frmPrint(string filter_data)
        {
            InitializeComponent();
            this.filter = filter_data;
        }

        private void frmPrint_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsStudentData.DataTable' table. You can move, or remove it, as needed.
            DataTableBindingSource.Filter = "course_name = '" + filter + "'";
            this.dataTableTableAdapter.Fill(this.dsStudentData.DataTable);
            rvStudent.SetDisplayMode(DisplayMode.PrintLayout);
            rvStudent.ZoomMode = ZoomMode.Percent;
            rvStudent.ZoomPercent = 50;
            rvStudent.RefreshReport();
        }
    }
}
