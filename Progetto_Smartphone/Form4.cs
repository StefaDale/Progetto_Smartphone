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
    public partial class Form4 : Form
    {
        //Dictionary to manage chat instances by their unique chat numbers
        private Dictionary<int, FormChat> chatForms = new Dictionary<int, FormChat>();

        public Form4()
        {
            InitializeComponent();
            InitializeChatEvents(); //Initialize events for chat labels
        }

        private void InitializeChatEvents()
        {
            //Assign click event for each label to open the corresponding chat form
            Chat1Label.Click += (s, e) => OpenChat(1);
            Chat2Label.Click += (s, e) => OpenChat(2);
            Chat3Label.Click += (s, e) => OpenChat(3);
            Chat4Label.Click += (s, e) => OpenChat(4);
            Chat5Label.Click += (s, e) => OpenChat(5);
            Chat6Label.Click += (s, e) => OpenChat(6);
            Chat7Label.Click += (s, e) => OpenChat(7);
            Chat8Label.Click += (s, e) => OpenChat(8);
        }

        private void OpenChat(int chatNumber)
        {
            //Check if the chat form already exists and is not disposed
            if (!chatForms.ContainsKey(chatNumber) || chatForms[chatNumber] == null || chatForms[chatNumber].IsDisposed)
            {
                chatForms[chatNumber] = new FormChat(chatNumber); // Create a new chat form instance for the specific chat number

                //Subscribe to the event that updates the chat label when a message is sent
                chatForms[chatNumber].OnMessageSent += UpdateChatLabel;
            }

            chatForms[chatNumber].Show(); //Show the chat form
            chatForms[chatNumber].BringToFront(); //Bring the form to the front if multiple forms are open
        }

        //Method to update the chat label with the last sent message
        private void UpdateChatLabel(int chatNumber, string message)
        {
            //Update the label text based on the chat number and the message sent
            switch (chatNumber)
            {
                case 1: Chat1Label.Text = "Chat 1: " + message; break;
                case 2: Chat2Label.Text = "Chat 2: " + message; break;
                case 3: Chat3Label.Text = "Chat 3: " + message; break;
                case 4: Chat4Label.Text = "Chat 4: " + message; break;
                case 5: Chat5Label.Text = "Chat 5: " + message; break;
                case 6: Chat6Label.Text = "Chat 6: " + message; break;
                case 7: Chat7Label.Text = "Chat 7: " + message; break;
                case 8: Chat8Label.Text = "Chat 8: " + message; break;
            }
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form4_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }
    }
}
