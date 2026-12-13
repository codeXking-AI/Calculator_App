using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.Collections.Specialized;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void equal_Click(object sender, EventArgs e)
        {

        }

        private void seven_Click(object sender, EventArgs e)
        {
            tbOut.Text += "7";
        }

        private void eight_Click(object sender, EventArgs e)
        {
            tbOut.Text += "8";
        }

        private void nine_Click(object sender, EventArgs e)
        {
            tbOut.Text += "9";
        }

        private void four_Click(object sender, EventArgs e)
        {
            tbOut.Text += "4";
        }

        private void five_Click(object sender, EventArgs e)
        {
            tbOut.Text += "5";
        }

        private void six_Click(object sender, EventArgs e)
        {
            tbOut.Text += "6";
        }

        private void one_Click(object sender, EventArgs e)
        {
            tbOut.Text += "1";
        }

        private void two_Click(object sender, EventArgs e)
        {
            tbOut.Text += "2";
        }

        private void three_Click(object sender, EventArgs e)
        {
            tbOut.Text += "3";
        }

        private void zero_Click(object sender, EventArgs e)
        {
            tbOut.Text += "0";
        }

        private void comma_Click(object sender, EventArgs e)
        {
            tbOut.Text += ".";
        }

        private void multiply_Click(object sender, EventArgs e)
        {
            tbOut.Text += "*";
        }

        private void devide_Click(object sender, EventArgs e)
        {
            tbOut.Text += "/";
        }

        private void add_Click(object sender, EventArgs e)
        {
            tbOut.Text += "+";
        }

        private void subtract_Click(object sender, EventArgs e)
        {
            tbOut.Text += "-";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tbOut.Text += "(";
            
        }

        private void Cbracket_Click(object sender, EventArgs e)
        {
            tbOut.Text += ")";
        }

        private void Sqrt_Click(object sender, EventArgs e)
        {
            tbOut.Text += "sqrt(";
        }

        private void power_Click(object sender, EventArgs e)
        {
            tbOut.Text += "^";
        }

        private void DEL_Click(object sender, EventArgs e)
        {
            string output = tbOut.Text;
            tbOut.Text = output.Remove(output.Length - 1, 1);
            
        }

        private void clear_Click(object sender, EventArgs e)
        {
            tbOut.Text = "";
        }
    }
}
