using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace darceyReviewer
{
    public partial class frmStudentForm : Form
    {
        classcon cls = new classcon();

        //since may selection/cell-click na dito. need natin ng paglalagyan ng information
        student_info student = new student_info();
        public frmStudentForm()
        {
            InitializeComponent();
        }

        private void frmStudentForm_Load(object sender, EventArgs e)
        {
            string sql_dgv = "select stud_num, fname, lname, course_code from vw_students";
            cls.loaddgv(dgv_vw_student, sql_dgv);
            //loading data fo cbo's
            string sql_filter_course = "select cid, course_code from tbl_course";
            string displaymem = "course_code";
            string valuemem = "cid";
            cls.loadcbo(cbo_course, sql_filter_course, displaymem, valuemem);

            //resets dgv's tag value to empty string. later will be use on if-else blocks para ma-test if null
            //di sya ginamit sa frmShowGrades kasi walang selection na process don. more on viewing lang doon.
            //dito kasi is need na yung cell-click
            dgv_vw_student.Tag = "";

            dgv_vw_student.BeginInvoke((Action)(() => dgv_vw_student.FindForm().ActiveControl = null));
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string sql_dgv = "select stud_num, fname, lname, course_code from vw_students";
            cls.loaddgv(dgv_vw_student, sql_dgv);
            //loading data fo cbo's
            string sql_filter_course = "select cid, course_code from tbl_course";
            string displaymem = "course_code";
            string valuemem = "cid";
            cls.loadcbo(cbo_course, sql_filter_course, displaymem, valuemem);

            //resets dgv's tag value to empty string. later will be use on if-else blocks para ma-test if null
            //di sya ginamit sa frmShowGrades kasi walang selection na process don. more on viewing lang doon.
            //dito kasi is need na yung cell-click
            dgv_vw_student.Tag = "";

            dgv_vw_student.BeginInvoke((Action)(() => dgv_vw_student.FindForm().ActiveControl = null));

            //clear text fields
            txtStudNum.Text = "";
            txtFname.Text = "";
            txtLname.Text = "";
            cbo_course.SelectedIndex = 0;

            //clear student object variables
            student.stud_num = "";
            student.fname = "";
            student.lname = "";
            student.course_no = 1;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //"this" keyword is partaining sa mismong forms na to.
            //it closes the form.
            this.Close();
        }

        private void dgv_vw_student_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >0) {
                //gumawa daw ng dgvrow na may name na selected_row_data.
                //lagyan/i-fill daw yung selected_row_data gamit ang data ng dgv_vw_student(name ng dgv ng form na to).
                DataGridViewRow selected_row_data = dgv_vw_student.Rows[e.RowIndex];

                //yung cell[0] value daw ni selected_row_data is ilagay dgv_vw_student.Tag
                //same on the rest pero kay student object mo naman ilalagay.
                dgv_vw_student.Tag = selected_row_data.Cells[0].Value.ToString();
                student.stud_num = selected_row_data.Cells[0].Value.ToString();
                student.fname = selected_row_data.Cells[1].Value.ToString();
                student.lname = selected_row_data.Cells[2].Value.ToString();

                //student.course_no(see the student_info.cs) is an int data type,
                //it means na need natin mag pass ng int value.
                //since selected_row_data.Cells[3].Value.ToString() is actually a string("BSIT","BSHM","BSTM" etc).
                //we need to find what is the "int equivalent"" nya sa cbo_course(combo box sa form na to)
                //using cbo_course.FindStringExact(<the actual string value like: BSIT, BSHM, BSTM etc>);
                //converting it to (0,1,2 etc)
                //+1 para maging (1,2,3) which is same as cid primary key column on tbl_course
                student.course_no = cbo_course.FindStringExact(selected_row_data.Cells[3].Value.ToString()) + 1;

                //dynamically add the text sa mga textbox mo using student object's variable values
                txtStudNum.Text = student.stud_num;
                txtFname.Text = student.fname;
                txtLname.Text = student.lname;

                //since na convert natin yung selected_row_data.Cells[3].Value.ToString() to its numeric form based sa cbo_course
                //we can now use this to set the index.
                //dynamically adapts sa cell-click.
                cbo_course.SelectedValue = student.course_no;
            }
            
        }

        private void btnAddEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dgv_vw_student.Tag.ToString())) {
                //pass the textfield and combobox values to student object
                student.stud_num = txtStudNum.Text;
                student.fname = txtFname.Text;
                student.lname = txtLname.Text;
                student.course_no = Convert.ToInt32(cbo_course.SelectedValue);

                //check if the groupbox gbFields has empty textboxes. see the classcon.cs(cls inherits classcon)
                //if return true then mag insert na, else a message will appear promopting to fill all fields.
                if (cls.checkfields(gbFields))
                {
                    string sql = "insert into tbl_student(stud_num, fname, lname, course_no)values(?,?,?,?)";
                    cls.insert_or_update(student, sql);
                }
                else {
                    MessageBox.Show("Please fill all the fields!");
                }

            } else if (!string.IsNullOrEmpty(dgv_vw_student.Tag.ToString())) {

                student.stud_num = txtStudNum.Text;
                student.fname = txtFname.Text;
                student.lname = txtLname.Text;
                student.course_no = Convert.ToInt32(cbo_course.SelectedValue);

                if (cls.checkfields(gbFields))
                {
                    string sql = "update tbl_student set stud_num=?, fname=?, lname=?, course_no=? where stud_num=?";
                    string where_clause = dgv_vw_student.Tag.ToString();
                    cls.insert_or_update(student, sql, where_clause);
                }
                else
                {
                    MessageBox.Show("Please fill all the fields!");
                }
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            //if may laman na string si dgv_vw_student true daw
            if (!string.IsNullOrEmpty(dgv_vw_student.Tag.ToString()))
            {
                //by this stage yung string value ni .tag is = stud_num kasi nakabased ito sa .Cells[0].Vallue.ToString() during cell-click
                string sql = "delete from tbl_student where stud_num=?";
                string where_clause = dgv_vw_student.Tag.ToString(); //example dgv_vw_student.Tag.ToString() contains "2400084" string
                cls.delete(sql, where_clause); //again using cls to access methods/functions like delete
            }
            else {
                MessageBox.Show("Please select Students");
            }
        }
    }
}
