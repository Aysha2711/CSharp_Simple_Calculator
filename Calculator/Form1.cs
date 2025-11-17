using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {

        Double Rvalue = 0;
        string operation = "";
        bool isOperationPerform = false;
        

        public Form1()
        {
            InitializeComponent();
            lblcurrentOp.Text = " ";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //operator

            Button button = (Button)sender;

            if (Rvalue != 0)
            {
                button6.PerformClick();
                operation = button.Text;
                lblcurrentOp.Text = lblcurrentOp.Text + Rvalue + " " + operation;
                isOperationPerform = true;

            }
            else 
            {
                operation = button.Text;
                Rvalue = Double.Parse(txtResult.Text);
                lblcurrentOp.Text = lblcurrentOp.Text + Rvalue + " " + operation;
                isOperationPerform = true;
            }

        }
          
        private void button3_Click(object sender, EventArgs e)
        {
            // operands

            if(txtResult.Text=="0" || (isOperationPerform))
            {
                txtResult.Clear();
                isOperationPerform = false;
            }
            
            Button button = (Button)sender;
            if(button.Text==".")
            {
                if(!txtResult.Text.Contains("."))
                {
                    txtResult.Text=txtResult.Text + button.Text;
                }
            }
            else
            {
                txtResult.Text = txtResult.Text + button.Text;
            }


             
        }

        private void button14_Click(object sender, EventArgs e)
        {
            txtResult.Text = "0";
            
        }

        private void button13_Click(object sender, EventArgs e)
        {
            txtResult.Text = "0";
            Rvalue = 0;
            lblcurrentOp.Text = "";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            switch(operation)
            {
                case "+":
                    txtResult.Text = (Rvalue + Double.Parse(txtResult.Text)).ToString();
                    break;

                case "-":
                    txtResult.Text = (Rvalue - Double.Parse(txtResult.Text)).ToString();
                    break;

                case "*":
                    txtResult.Text = (Rvalue * Double.Parse(txtResult.Text)).ToString();
                    break;

                case "/":
                    txtResult.Text = (Rvalue / Double.Parse(txtResult.Text)).ToString();
                    break;

                default:
                    break;
            }

            Rvalue = Double.Parse(txtResult.Text);
            lblcurrentOp.Text = "";
        }
    }
}
