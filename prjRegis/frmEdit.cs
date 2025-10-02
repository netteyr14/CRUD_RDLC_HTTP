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
    public partial class frmEdit : Form
    {
        classCon conn;
        studentObject student;
        public frmEdit(studentObject student_data)
        {
            InitializeComponent();
            conn = new classCon();
            this.student = student_data;
        }

        private async void frmEdit_Load(object sender, EventArgs e)
        {
            await conn.loadCBO(cboCourse, "route_get_courses", "course_name", "cid");
            txtStudNum.Text = student.stud_num;
            txtFname.Text = student.fname;
            txtLname.Text = student.lname;
            cboCourse.SelectedIndex = cboCourse.FindStringExact(student.course_code);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            student.stud_num = txtStudNum.Text;
            student.fname = txtFname.Text;
            student.lname = txtLname.Text;
            student.course_id = Convert.ToInt32(cboCourse.SelectedValue);
            await conn.updateStudent(student, "route_put_student");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
