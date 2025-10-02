using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Windows.Forms;
using System.Data;
namespace prjRegis
{
    internal class classCon
    {
        private static HttpClient client = new HttpClient();

        public async Task loadDGV(DataGridView dgv, string table_route, string search="") {
            string url = $"http://localhost:5000/{table_route}";
            if (!string.IsNullOrWhiteSpace(search)) {
                url += "?search=" + Uri.EscapeDataString(search);
            }
            var response = await client.GetStringAsync(url);
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(response);

            if (dt != null)
            {
                dgv.DataSource = dt;
                dgv.Tag = "";
                dgv.ClearSelection();
                dgv.BeginInvoke((Action)(() => dgv.FindForm().ActiveControl = null));
            }
            else { 
                dgv.Rows.Clear();
            }
        }

        public async Task loadCBO(ComboBox cbo, string table_route, string displayMem, string valueMeme)
        {
            string url = $"http://localhost:5000/{table_route}";
            var response = await client.GetStringAsync(url);
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(response);

            if (dt != null)
            {
                cbo.DataSource = dt;
                cbo.DisplayMember = displayMem;
                cbo.ValueMember = valueMeme;
            }
            else
            {
                cbo.DataSource = null;
            }
        }

        public async Task insertStudent(studentObject student_info, string search="") {
            string formated = Uri.EscapeDataString(search);
            string url = "http://localhost:5000/route_post_student";
            string json = JsonConvert.SerializeObject(student_info);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(url,content);

            string result = await response.Content.ReadAsStringAsync();
            MessageBox.Show("Message" + result, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        public async Task updateStudent(studentObject student, string route) {
            string url = $"http://localhost:5000/{route}";
            string json = JsonConvert.SerializeObject(student);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync(url, content);

            string result = await response.Content.ReadAsStringAsync();
            MessageBox.Show("Message: "+result, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
