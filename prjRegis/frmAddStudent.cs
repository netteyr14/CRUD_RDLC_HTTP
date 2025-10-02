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
    public partial class frmAddStudent : Form
    {
        classCon conn;
        studentObject student;
        public frmAddStudent()
        {
            InitializeComponent();
            conn = new classCon();
            student = new studentObject();
        }

        private async void frmAddStudent_Load(object sender, EventArgs e)
        {
            await conn.loadCBO(cboCourse, "route_get_courses", "course_name", "cid");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            student.stud_num = txtStudNum.Text;
            student.fname = txtFname.Text;
            student.lname = txtLname.Text;
            student.course_id = Convert.ToInt32(cboCourse.SelectedIndex)+1;
            await conn.insertStudent(student);
            this.Close();
        }
    }
}
