using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06_ELLMS_ACTIVITY_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        { 



            

             
            string lastName = textLastName.Text;
            string firstName = textFirstName.Text;
            string middleName = textMiddleName.Text;

            
            string gender = radioMale.Checked ? "Male" : "Female";

            
            string day = comboDay.SelectedItem?.ToString() ?? "01";
            string month = comboMonth.SelectedItem?.ToString() ?? "01";
            string year = comboYear.SelectedItem?.ToString() ?? "2000";
            string dateOfBirth = $"{month}/{day}/{year}";

            
            string program = comboProgram.SelectedItem?.ToString() ?? "Not Selected";

            
            string message = $"Student name: {firstName} {middleName} {lastName}\n" +
                             $"Gender: {gender}\n" +
                             $"Date of birth: {dateOfBirth}\n" +
                             $"Program: {program}";

            MessageBox.Show(message, "Student Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       
        private void Form1_Load_1(object sender, EventArgs e)
        {
     
            for (int day = 1; day <= 31; day++)
            {
                comboDay.Items.Add(day);
            }

         
            for (int month = 1; month <= 12; month++)
            {
                comboMonth.Items.Add(month);
            }

            
            for (int year = 1950; year <= DateTime.Now.Year; year++)
            {
                comboYear.Items.Add(year);
            }

          
            comboProgram.Items.Add("Bachelor of Science in Computer Science");
            comboProgram.Items.Add("Bachelor of Science in Information Technology");
            comboProgram.Items.Add("Bachelor of Science in Information Systems");
            comboProgram.Items.Add("Bachelor of Science in Computer Engineering");
        }
    }
    }
    


