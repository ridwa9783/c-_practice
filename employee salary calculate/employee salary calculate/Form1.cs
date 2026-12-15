using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace employee_salary_calculate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblstudentname_Click(object sender, EventArgs e)
        {

        }

        private void lblprogrmingmarks_Click(object sender, EventArgs e)
        {

        }

        private void btncompute_Click(object sender, EventArgs e)
        {


            try
            {
                // STEP 1: VARIABLES

                string name = txtname. Text.Trim();

                int salary = int.Parse(txtbasic.Text);
                int hours = int.Parse(txtovertimehours.Text);
                int bonus = int.Parse(txtbonus.Text);

                int overtimePayment;
                int grossSalary;

                double tax;
                double netSalary;


                // STEP 2: VALIDATE NAME

                if (name == "")
                {
                    MessageBox.Show("Name cannot be empty");
                    return;
                }
                else if (name.Length < 3)
                {
                    MessageBox.Show("Name must contain at least 3 characters");
                    return;
                }
                else if (name.Any(char.IsDigit))
                {
                    MessageBox.Show("Name cannot contain numbers");
                    return;
                }
                else if (!char.IsUpper(name[0]))
                {
                    MessageBox.Show("Name must start with capital letter");
                    return;
                }


                // STEP 3: VALIDATE SALARY

                if (!ValidateSalary(salary, hours, bonus))
                {
                    MessageBox.Show("Invalid Salary, Hours or Bonus");
                    return;
                }


                // STEP 4: CALCULATIONS

                overtimePayment = CalculateOvertime(hours);

                grossSalary = CalculateGrossSalary(
                    salary, overtimePayment, bonus);

                tax = CalculateTax(grossSalary);

                netSalary = CalculateNetSalary(grossSalary, tax);


                // STEP 5: DISPLAY RESULT

                DisplayResult(grossSalary, tax, netSalary);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Please enter valid numbers: " + ex.Message);
            }
        }


        // VALIDATE SALARY

        private bool ValidateSalary(int salary, int hours, int bonus)
        {
            if (salary <= 0)
                return false;

            if (hours < 0 || hours > 100)
                return false;

            if (bonus < 0 || bonus > 10000)
                return false;

            return true;
        }


        // CALCULATE OVERTIME

        private int CalculateOvertime(int hours)
        {
            return hours * 15;
        }


        // CALCULATE GROSS SALARY

        private int CalculateGrossSalary(
            int salary, int overtimePayment, int bonus)
        {
            return salary + overtimePayment + bonus;
        }


        // CALCULATE TAX

        private double CalculateTax(int grossSalary)
        {
            return grossSalary * 0.05;
        }


        // CALCULATE NET SALARY

        private double CalculateNetSalary(
            int grossSalary, double tax)
        {
            return grossSalary - tax;
        }


        // DISPLAY RESULT

        private void DisplayResult(
            int grossSalary, double tax, double netSalary)
        {
            lblsalary.Text = grossSalary.ToString();

            lblrent.Text = tax.ToString("F2");

           lblnet.Text = netSalary.ToString("F2");
        }


        // EXTRA CHALLENGE: REF AND DEFAULT ARGUMENT

        private void AddBonus(ref int salary, int bonus = 100)
        {
            salary = salary + bonus;
        }







        
        private void lblhourday_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}



            


        

    
