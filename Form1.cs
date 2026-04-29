using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirstWinFormsProject
{
    public partial class Form1 : Form
    {
        double firstNumber;
        double secondNumber;
        string operation;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            textBox1.Text += "8";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
            button15.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
            button11.Enabled = true;
            button12.Enabled = true;
            button13.Enabled = true;
            button14.Enabled = true;
            button18.Enabled = true;
            button15.Enabled = true;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(textBox1.Text);
            operation = "+";
            textBox1.Text += "+";
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button18.Enabled = false;
            button15.Enabled = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(textBox1.Text);
            operation = "-";
            textBox1.Text += "-";
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button18.Enabled = false;
            button15.Enabled = false;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(textBox1.Text);
            operation = "*";
            textBox1.Text += "*";
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button18.Enabled = false;
            button15.Enabled = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(textBox1.Text);
            operation = "/";
            textBox1.Text += "/";
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button18.Enabled = false;
            button15.Enabled = false;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button18.Enabled = false;
            button15.Enabled = false;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            string[] parts;
            double? result =  null;

            switch (operation)
            {
                case "+":
                    parts = textBox1.Text.Split('+');
                    secondNumber = Convert.ToDouble(parts[1]);

                    result = firstNumber + secondNumber;
                    break;

                case "-":
                    parts = textBox1.Text.Split('-');
                    secondNumber = Convert.ToDouble(parts[1]);
                    result = firstNumber - secondNumber;
                    break;

                case "*":
                    parts = textBox1.Text.Split('*');
                    secondNumber = Convert.ToDouble(parts[1]);

                    result = firstNumber * secondNumber;
                    break;

                case "/":
                    parts = textBox1.Text.Split('/');
                    secondNumber = Convert.ToDouble(parts[1]);

                    result = firstNumber / secondNumber;
                    break;

                case "%":
                    parts = textBox1.Text.Split('%');
                    secondNumber = Convert.ToDouble(parts[1]);

                    result = firstNumber % secondNumber;
                    break;
                default:
                    result = Convert.ToDouble(textBox1.Text);
                    break;
            }

            textBox1.Text = result.ToString();
            button15.Enabled = false;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Text += ".";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(textBox1.Text);
            operation = "%";
            textBox1.Text += "%";
            button11.Enabled = false;
            button12.Enabled = false;
            button13.Enabled = false;
            button14.Enabled = false;
            button18.Enabled = false;
            button15.Enabled = false;
        }

    }
}
