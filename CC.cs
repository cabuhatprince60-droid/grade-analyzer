using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Cabuhatt_StudentGradeAnalyzer
{
    public partial class Form1 : Form
    {
        public struct Student
        {
            public string Name;
            public string Number;
            public double Prelim;
            public double Midterm;
            public double Final;
            public double Average;
            public string Remarks;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private double ComputeAverage(double p, double m, double f)
        {
            return (p + m + f) / 3.0;
        }
        private string GetRemarks(double avg)
        {
            return avg >= 75 ? "Passed" : "Failed";
        }

        
        private void DisplayResult(Student s)
        {
            listBox1.Items.Add($"Name: {s.Name}");
            listBox1.Items.Add($"Student Number: {s.Number}");
            listBox1.Items.Add($"Prelim: {s.Prelim}");
            listBox1.Items.Add($"Midterm: {s.Midterm}");
            listBox1.Items.Add($"Final: {s.Final}");
            listBox1.Items.Add($"Average: {s.Average:F2}");
            listBox1.Items.Add($"Remarks: {s.Remarks}");
            listBox1.Items.Add("----------------------------");
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            NAME.Clear();
            NUMBER.Clear();
            PRELIMTXT.Clear();
            MIDTERMTXT.Clear();
            FINALTXT.Clear();
            listBox1.Items.Clear();

           NAME.Focus();
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            NAME.Clear();
            NUMBER.Clear();
            PRELIMTXT.Clear();
            MIDTERMTXT.Clear();
            FINALTXT.Clear();
            listBox1.Items.Clear();

            NAME.Focus();
        
    }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (!double.TryParse(PRELIMTXT.Text, out double prelim) ||
              !double.TryParse(MIDTERMTXT.Text, out double midterm) ||
              !double.TryParse(FINALTXT.Text, out double final))
            {
                MessageBox.Show("Please enter valid numeric grades.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Student s = new Student
            {
                Name = NAME.Text,
                Number = NUMBER.Text,
                Prelim = prelim,
                Midterm = midterm,
                Final = final
            };

            s.Average = ComputeAverage(s.Prelim, s.Midterm, s.Final);
            s.Remarks = GetRemarks(s.Average);

            DisplayResult(s);
        }
    }
}
