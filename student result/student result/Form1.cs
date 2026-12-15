using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_result
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {


            try
            {
                string fullname;
                //reading the full name
                fullname = txtstudentname.Text.Trim();

                if (fullname == "")
                {
                    MessageBox.Show("waxaa soo galisaa magacaaga oo dhameestiran");
                    return;
                }
                //cheking fulname contain number
                if (fullname.Any(char.IsDigit))
                {

                    MessageBox.Show("fullname is not allowed digit");
                    return;


                }
                if (!char.IsUpper(fullname[0]))
                {
                    MessageBox.Show("first letter is star  with capital letter");
                    return;
                }

                //cheking  length of fullname
                if (fullname.Length < 8)
                {
                    MessageBox.Show("minimun  full name  8 character ");
                    return;
                }
                //cheking validation marks
                double programing, database, networking;

                //use converting parse
                programing = double.Parse(txtprogrmig.Text);
                database = double.Parse(txtdatabase.Text);
                networking = double.Parse(txtnetworking.Text);
                //cheing validation
                if (!validatemarks(programing, database, networking))
                {
                    MessageBox.Show("marks looma ogola negative or marks looma ogalo inuu ka bato 100 ");
                    return; ;

                }

                //calculating  the sum marks  using function
                double totalmarks;
                //calling  method (3 argument
                totalmarks = summars(programing, database, networking);
                lbltotalmarks.Text = totalmarks.ToString();

                //caaling calculating average
                double average;
                average = averagemarks(totalmarks);
                lblavrg.Text = average.ToString("f2");


                //creating varible  to store garde ama calling garde
                string grades = grade(average);
                lblgard.Text = grades;

                //creating varaible tp store status

                string result;
                result =  status(average);
                lblstatus.Text = result.ToString();








            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxaa loo ogolyahy only marks");
            }

        }
        //validation markas
        bool validatemarks(double p, double d, double n)
        {
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                MessageBox.Show("marks not allowed negative or marks 100");
                return false;
            }
            return true;


        }

        public double summars(double p, double d, double n)
        {

            double sum = p + d + n;

            //return sum
            return sum;
        }

        //creating  function is used  to calculate avergare
        public double averagemarks(double total)
        {
            //creating local varible 
            double average = total / 3;
            return average;


        }

        //method garade
        public string grade(double garde)
        {
            //cheking  condition  marks of grade
            if (garde >= 90)
            {
                return "A";

            }
            else if (garde >= 80)
            {
                return "B";

            }
            else
            {
                return "fail";
            }
        }

        //creing 
        public string status(double garde)
        { 
            //cheking  conditon 
            if (garde > 80)
            {
                return "pass";
            }
            else
            {
                return "fail";
            }
        }
    }

}


