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
    public partial class Form5 : Form
    {
        string ContactName, ContactNumber;

        //Dictionary to store contacts with Name as key and Number as value
        Dictionary<string, string> PhoneBook = new Dictionary<string, string>();

        public Form5()
        {
            InitializeComponent();
        }

        private void AddContactButton_Click(object sender, EventArgs e)
        {
            ContactName = AddNameTextBox.Text.Trim(); //Retrieves and trims the input name
            ContactNumber = AddNumberTextBox.Text.Trim(); //Retrieves and trims the input number

            //Check if either name or number is empty
            if (string.IsNullOrEmpty(ContactName) || string.IsNullOrEmpty(ContactNumber) || AddNameTextBox.Text == "Name..." || AddNumberTextBox.Text == "Number...")
            {
                MessageBox.Show("Insert a name and a number.", "Phonebook", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Check if the contact already exists in the PhoneBook
            if (!PhoneBook.ContainsKey(ContactName))
            {
                PhoneBook.Add(ContactName, ContactNumber); //Add the new contact to the PhoneBook
                AggiornaRubrica(); //Update the contact list display
                MessageBox.Show("Contact successfully created", "PhoneBook", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                //Show an error if the contact already exists
                MessageBox.Show(String.Format("A contact already exists with the name {0}, change the name and try again.", ContactName), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AddNameTextBox.Text = "Name...";
            AddNumberTextBox.Text = "Number...";
        }


        //Method to update the phonebook
        private void AggiornaRubrica()
        {
            PhoneBookListBox.Items.Clear(); //Clears the current list
            foreach (var Contact in PhoneBook)
            {
                //Add each contact to the list box in "Name: Number" format
                PhoneBookListBox.Items.Add(string.Format("{0}: {1}", Contact.Key, Contact.Value));
            }
        }

        private void RemoveContactButton_Click(object sender, EventArgs e)
        {
            ContactName = RemoveNameContactTextBox.Text.Trim(); //Retrieves and trims the input name

            //Check if the name field is empty
            if (string.IsNullOrEmpty(ContactName) || RemoveNameContactTextBox.Text == "Name...")
            {
                MessageBox.Show("Enter the name of the contact to be deleted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Check if the contact exists in the PhoneBook
            if (!PhoneBook.ContainsKey(ContactName))
            {
                MessageBox.Show(String.Format("The contact {0} is inexistent.", ContactName), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Confirm deletion of the contact
            var result = MessageBox.Show(string.Format("Are you sure you want to delete '{0}'?", ContactName), "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                PhoneBook.Remove(ContactName); //Remove the contact from the PhoneBook
                AggiornaRubrica(); //Update the contact list display
                MessageBox.Show(string.Format("The contact '{0}' was deleted.", ContactName), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            RemoveNameContactTextBox.Text = "Name...";
        }

        //Event that is called whenever the textbox change
        private void AddNumberTextBox_TextChanged(object sender, EventArgs e)
        {
            if (AddNumberTextBox.Text.Length > 11)
            {
                AddNumberTextBox.Text = AddNumberTextBox.Text.Substring(0, Math.Min(11, AddNumberTextBox.Text.Length)); //Truncate text to 11 characters max
                AddNumberTextBox.SelectionStart = AddNumberTextBox.Text.Length; //Keep cursor at the end of the text
            }
        }


        //Event that is called whenever a key is pressed when the textbox is selected
        private void AddNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; //Block non-numeric input
            }
        }

        // Event handler for the "Search Contact" button
        private void SearchContactButton_Click(object sender, EventArgs e)
        {
            // Check if the search input is empty
            if (string.IsNullOrEmpty(SearchNameTextBox.Text) || SearchNameTextBox.Text == "Name...")
            {
                MessageBox.Show("Enter the name of the contact to be searched!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ContactName = SearchNameTextBox.Text; // Use the name entered in the search textbox

            // Check if the contact exists in the PhoneBook
            if (PhoneBook.ContainsKey(ContactName))
            {
                ContactNumber = PhoneBook[ContactName]; // Retrieve the contact number
                MessageBox.Show(string.Format("The contact number for {0} is {1}", ContactName, ContactNumber), "Contact Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The contact does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            SearchNameTextBox.Text = "Name...";
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form5_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }

        private void AddNumberTextBox_Click(object sender, EventArgs e)
        {
            AddNumberTextBox.Clear();
        }

        private void AddNameTextBox_Click(object sender, EventArgs e)
        {
            AddNameTextBox.Clear();
        }

        private void RemoveNameContactTextBox_Click(object sender, EventArgs e)
        {
            RemoveNameContactTextBox.Clear();
        }

        private void SearchNameTextBox_Click(object sender, EventArgs e)
        {
            SearchNameTextBox.Clear();
        }
    }
}
