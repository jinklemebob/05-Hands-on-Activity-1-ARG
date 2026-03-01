using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class FormLabel : Form
    {
        public FormLabel()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 31; i++)
            {
                DayCMBox.Items.Add(i);
            }
            for (int n = 1; n <= 12; n++)
            {
                MonthCMBox.Items.Add(n);
            }
            for (int x = 1900; x <= 2026; x++)
            {
                YearCMBox.Items.Add(x);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            String firstName = FNameTextField.Text;
            String middleName = MNameTextField.Text;
            String lastName = LNameTextField.Text;
            String daySelect = DayCMBox.SelectedItem.ToString();
            String monthSelect = MonthCMBox.SelectedItem.ToString();
            String yearSelect = YearCMBox.SelectedItem.ToString();
            String gender = "";

            if (MaleRButton.Checked)
            {
                gender = "Male";
                
            }
            else if (FemaleRButton.Checked)
            {
                gender = "Female";
               
            }

            MessageBox.Show("Student Name: " + firstName + " " + middleName + " " + lastName + "\nGender: " + gender +
                   "\nDate Of Birth: " + daySelect + "/" + monthSelect + "/" + yearSelect);



        }

        private void DayCMBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }

