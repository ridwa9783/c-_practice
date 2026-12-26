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

namespace Bank_Account_Management_System
{
    public partial class Form1 : Form
    {
        SqlConnection conn=new SqlConnection("data source=localhost\\SQLEXPRESS01; Initial catalog=BankDB;Integrated security=true");
        public Form1()
        {
            InitializeComponent();
        }
        //string constring = "data source=localhost\\SQLEXPRESS01; Initial catalog=BankDB;Integrated security=true";

        private void btnsaves_Click(object sender, EventArgs e)
        {

            if (txtacountname.Text == "")
            {
                MessageBox.Show("Please enter account name.");
                return;
            }

            decimal deposit;

            if (!decimal.TryParse(txtdeposit.Text, out deposit) || deposit <= 0)
            {
                MessageBox.Show("Deposit must be greater than 0.");
                return;
            }

            try
            {
                conn.Open();

                string query;

                if (txtdata.Text == "")
                {
                    query = "INSERT INTO Accounts (fullname, Deposit) VALUES (@fullname, @Deposit)";
                }
                else
                {
                    query = "INSERT INTO Accounts (fullname, Deposit, DateOfCreateAccount) VALUES (@fullname, @Deposit, @DateOfCreateAccount)";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@fullname", txtacountname.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);

                if (txtdata.Text != "")
                {
                    cmd.Parameters.AddWithValue("DateOfCreateAccount", txtdata.Text);
                }

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Account saved successfully.");

                READ();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtacountid.Text == "")
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            try
            {
                decimal deposit;

                if (!decimal.TryParse(txtdeposit.Text, out deposit) || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0.");
                    return;
                }

                conn.Open();

                string query;

                if (txtdata.Text == "")
                {
                    query = "UPDATE Accounts SET fullname=@fullname, Deposit=@Deposit WHERE AccountID=@AccountID";
                }
                else
                {
                    query = "UPDATE Accounts SET fullname=@fullname, Deposit=@Deposit, DateOfCreateAccount=@DateOfCreateAccount WHERE AccountID=@AccountID";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@fullname", txtacountname.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@AccountID", int.Parse(txtacountid.Text));

                if (txtdata.Text != "")
                {
                    cmd.Parameters.AddWithValue("@DateOfCreateAccount", txtdata.Text);
                }

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Updated successfully.");
                else
                    MessageBox.Show("Account not found.");

                conn.Close();

                READ();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }


        private void btndelete_Click(object sender, EventArgs e)
        {
            //validation to check if the txtID is empty
            if (txtacountid.Text == "")
            {
                MessageBox.Show("Please select an account.");
                return;
            }
            else
            {
                //exception
                try
                {
                    conn.Open();

                    string query = "DELETE FROM Accounts WHERE AccountID=@AccountID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@AccountID", int.Parse(txtacountid.Text));

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Delete successfully.");
                    }
                    else
                    {
                        MessageBox.Show("this data not found.");
                    }

                    conn.Close();

                    READ();
                }
                catch (Exception ex)
                {
                    conn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtacountid.Clear();
            txtacountname.Clear();
            txtdeposit.Clear();
            txtdata.Clear();

            dataGridView1.ClearSelection();

            txtacountname.Focus();
        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Accounts", conn);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                lblcounts.Text = count.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        public void READ()
        {
            string query = "SELECT * FROM Accounts";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }

}