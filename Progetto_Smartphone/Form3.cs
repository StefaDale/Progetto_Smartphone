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
    public partial class Form3 : Form
    {
        string SelectedDate, ReminderText; //Store selected date and reminder text

        public Form3()
        {
            InitializeComponent();
        }

        private void AddReminderButton_Click(object sender, EventArgs e)
        {
            //Retrieves the selected date from the calendar
            SelectedDate = monthCalendar1.SelectionStart.ToShortDateString();
            ReminderText = ReminderTextBox.Text;

            //Checks if the user entered a reminder text
            if (string.IsNullOrWhiteSpace(ReminderText) || ReminderText == "Title...")
            {
                MessageBox.Show("Enter a text for the reminder.", "Calendar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                //Adds the reminder to the ListBox
                ReminderListBox.Items.Add(string.Format("{0}: {1}", SelectedDate, ReminderText));

                //Reset the TextBox after adding the reminder
                ReminderTextBox.Text = "Title...";
            }
        }

        private void DeleteReminderButton_Click(object sender, EventArgs e)
        {
            //Retrieves the selected date from the calendar
            SelectedDate = monthCalendar1.SelectionStart.ToShortDateString();
            bool found = false;

            //Loops through the ListBox items in reverse order to prevent index shifting issues when removing items
            for (int i = ReminderListBox.Items.Count - 1; i >= 0; i--)
            {
                string itemText = ReminderListBox.Items[i].ToString();

                //Checks if the item starts with the selected date, then removes it
                if (itemText.StartsWith(SelectedDate))
                {
                    ReminderListBox.Items.RemoveAt(i);
                    found = true;
                }

                //Reset the TextBox after adding the reminder
                ReminderTextBox.Text = "Add title...";
            }

            //Displays a message if no reminders were found for the selected date
            if (!found)
            {
                MessageBox.Show("There is no reminder(s) on the selected date.", "Calendar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }

        private void ReminderTextBox_Click(object sender, EventArgs e)
        {
            ReminderTextBox.Clear();
        }
    }
}
