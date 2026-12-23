using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data;
using System.Data.SqlClient;

namespace SchoolDB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
             @"Data Source=Ridwa\SQLEXPRESS01;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True");

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Students", con);

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            DataTable dt = new DataTable();

            da.Fill(dt);

            DataRow row = dt.NewRow();

            row["StudentName"] = txtname.Text;
            row["Age"] = Convert.ToInt32(txtAge.Text);

            dt.Rows.Add(row);

            da.Update(dt);

            MessageBox.Show("Student Added Successfully");

            con.Close();
        }

        private void btnread_Click(object sender, EventArgs e)

        {
            SqlConnection con = new SqlConnection(
            @"Data Source=Ridwa\SQLEXPRESS01;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True");

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Students", con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
           
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
    @"Data Source=Ridwa\SQLEXPRESS01;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True");

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Students", con);

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            DataTable dt = new DataTable();

            da.Fill(dt);

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["StudentID"].Value);
            dt.PrimaryKey = new DataColumn[]
{
             dt.Columns["StudentID"]
};
            DataRow row = dt.Rows.Find(id);

            row["StudentName"] = txtname.Text;
            row["Age"] = Convert.ToInt32(txtAge.Text);

            da.Update(dt);

            MessageBox.Show("Student Updated Successfully");

            dataGridView1.DataSource = dt;
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
   @"Data Source=Ridwa\SQLEXPRESS01;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True");

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Students", con);

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dt.PrimaryKey = new DataColumn[]
            {
             dt.Columns["StudentID"]
            };

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["StudentID"].Value);

            DataRow row = dt.Rows.Find(id);

            row.Delete();

            da.Update(dt);

            MessageBox.Show("Student Deleted Successfully");

            dataGridView1.DataSource = dt;
        }
    }
}
