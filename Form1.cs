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
            try
            {
                string question = tbOut.Text;
                for(int i = 0; i < question.Length; i++)
                {
                    if (question[i] == 's' && question[i + 1] == 'q' && question[i + 2] == 'r' && question[i + 3] == 't')
                    {

                        string character = question.Substring(i + 4);
                        string num = "";
                        if(character[0] == '(')
                        {
                            int count = 1;
                            for (int j = 1; j < character.Length; j++)
                            {
                                if (character[j] == '(')
                                {
                                    count++;
                                }
                                else if (character[j] == ')')
                                {
                                    count--;
                                }
                                if (count == 0)
                                {
                                    num = character.Substring(1, j - 1);
                                    break;
                                }
                            }
                        }

                        tbOut.Text = tbOut.Text.Replace("sqrt(" + num + ")", Math.Sqrt(Convert.ToDouble(new DataTable().Compute(num, null))).ToString());
                        

                        question = tbOut.Text;   // refresh the copy
                        i = -1;                  // start again from the beginning
                    }
                }

                for (int i = 0; i < question.Length; i++)
                {
                    if (question[i] == '^')
                    {
                        string X = question.Substring(0, i);
                        string Y = question.Substring(i + 1);

                        if (X.EndsWith(")"))
                        {
                            int bracket = X.LastIndexOf("(");
                            X = X.Substring(bracket);
                        }
                        else
                        {
                            for (int j = X.Length - 1; j >= 0; j--)
                            {
                                if (X[j] == '+' || X[j] == '-' || X[j] == '*' || X[j] == '/')
                                {
                                    X = X.Substring(j + 1);
                                    break;
                                }
                            }
                        }

                        for (int j = 0; j < Y.Length; j++)
                        {
                            if (Y[j] == '+' || Y[j] == '-' || Y[j] == '*' || Y[j] == '/')
                            {
                                Y = Y.Substring(0, j);
                                break;
                            }
                        }

                        double baseNumber = Convert.ToDouble(new DataTable().Compute(X, null));
                        double powerNumber = Convert.ToDouble(Y);
                        string answer = Math.Pow(baseNumber, powerNumber).ToString();
                        tbOut.Text = tbOut.Text.Replace(X + "^" + Y, answer);

                        question = tbOut.Text;   // NEW: refresh the copy
                        i = -1;                  // NEW: start the loop again from the beginning
                    }
                }

                double result = Convert.ToDouble(new DataTable().Compute(tbOut.Text, null));
                tbOut.Text = result.ToString();
            }
            catch
            {
                tbOut.Text = "Syntax error";
            }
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
            if(tbOut.Text.Length > 0)
            {
                string output = tbOut.Text;
                tbOut.Text = output.Remove(output.Length - 1, 1);
            }
            
            
        }

        private void clear_Click(object sender, EventArgs e)
        {
            tbOut.Text = "";
        }
    }
}
