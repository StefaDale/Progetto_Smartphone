using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WMPLib;
using System.Runtime.InteropServices;
using System.IO;

namespace Progetto_Smartphone
{
    public partial class Form2 : Form
    {
        private string input = ""; //Stores the user's input expression

        public Form2()
        {
            InitializeComponent();
        }

        //
        //Number Buttons - Appends the clicked number to the input string
        //

        private void ZeroButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender; //Cast sender to Button, convert the datatype variable into a Button datatype 
            input += Btn.Text; //Append the button text to the input string
            OperationLabel.Text = input; //Update the display
        }

        private void OneButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void TwoButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void ThreeButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void FourButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void FiveButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void SixButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void SevenButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void EightButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void NineButton_Click(object sender, EventArgs e)
        {
            Button Btn = (Button)sender;
            input += Btn.Text;
            OperationLabel.Text = input;
        }

        //
        //Operator Buttons - Handles mathematical operators and prevents consecutive operator input
        //

        private void PlusButton_Click(object sender, EventArgs e)
        {
            if (input.Length == 0)
            {
                return; //Prevents adding an operator if no number is present
            }

            Button Btn = (Button)sender;
            char lastChar = input[input.Length - 1];

            if ("+-*/".Contains(lastChar))
            {
                input = input.Remove(input.Length - 1); //Remove last operator if another is pressed
            }

            input += Btn.Text;
            OperationLabel.Text = input;
        }

        private void MinusButton_Click(object sender, EventArgs e)
        {
            PlusButton_Click(sender, e); //Calls the same logic as PlusButton_Click
        }

        private void PerButton_Click(object sender, EventArgs e)
        {
            PlusButton_Click(sender, e);
        }

        private void TimesButton_Click(object sender, EventArgs e)
        {
            PlusButton_Click(sender, e);
        }

        //
        // Equal Button - Evaluates the mathematical expression and updates the display
        //

        private void EqualButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (input.Length == 0)
                {
                    OperationLabel.Text = "First, write an expression.";
                    return;
                }

                DataTable Dt = new DataTable(); //Create a DataTable instance to evaluate expressions
                
                /*
                What is a DataTable?
                A DataTable is a class in C# representing an in-memory table of data,
                organized in rows and columns, allowing manipulation and storage of structured data
                like a database table or spreadsheet.
                */

                var result = Dt.Compute(input, ""); //Compute the mathematical expression

                /*
                What is the Compute Method of a DataTable?
                The Compute method of a DataTable evaluates mathematical expressions on the data,
                with the first parameter being the expression and the second an optional filter condition.
                The result is returned as an object.
                */

                OperationLabel.Text = result.ToString(); //Display the result
                input = result.ToString(); //Store the result for further calculations
            }
            catch
            {
                OperationLabel.Text = "Error!"; //Display error message if evaluation fails
                input = ""; //Reset input
            }
        }

        //
        // Clear Button - Resets the input and label
        //

        private void ClearButton_Click(object sender, EventArgs e)
        {
            input = "";
            OperationLabel.Text = "0"; //Reset the display to default
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }
    }
}
