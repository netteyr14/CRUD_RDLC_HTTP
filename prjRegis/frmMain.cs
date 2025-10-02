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
    public partial class frmMain : Form
    {
        classCon conn;
        studentObject student;
        public frmMain()
        {
            InitializeComponent();
            conn = new classCon();
            student = new studentObject();
        }

        private void tsPrint_Click(object sender, EventArgs e)
        {
            dgv_students.Tag = "";
            dgv_students.ClearSelection();
            dgv_students.BeginInvoke((Action)(()=>dgv_students.FindForm().ActiveControl=null));
            frmPrint to_print = new frmPrint(cboCourse.Text);
            to_print.ShowDialog();
        }

        private async void frmMain_Load(object sender, EventArgs e)
        {
            dgv_students.AutoGenerateColumns = false;
            await conn.loadDGV(dgv_students, "route_get_students");
            await conn.loadCBO(cboCourse, "route_get_courses", "course_name", "cid");
        }

        private void tsAdd_Click(object sender, EventArgs e)
        {
            dgv_students.AutoGenerateColumns = false;
            dgv_students.Tag = "";
            dgv_students.ClearSelection();
            dgv_students.BeginInvoke((Action)(()=>dgv_students.FindForm().ActiveControl=null));
            frmAddStudent to_add = new frmAddStudent();
            to_add.ShowDialog();
        }

        private async void btnReset_Click(object sender, EventArgs e)
        {
            dgv_students.AutoGenerateColumns = false;
            await conn.loadDGV(dgv_students, "route_get_students");
        }

        private void dgv_students_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow rows = dgv_students.Rows[e.RowIndex];

                dgv_students.Tag = rows.Cells[0].Value.ToString();
                student.stud_num = rows.Cells[0].Value.ToString();
                student.fname = rows.Cells[1].Value.ToString();
                student.lname = rows.Cells[2].Value.ToString();
                student.course_code = rows.Cells[3].Value.ToString();
            }
        }

        private void tsEdit_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(dgv_students.Tag.ToString()))
            {
                frmEdit to_edit = new frmEdit(student);
                to_edit.ShowDialog();
            }
            else {
                MessageBox.Show("Please select a Record to Edit");
            }
            
        }
    }
}
