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
    public partial class FormChat : Form
    {
        public event Action<int, string> OnMessageSent; //Event to notify the main form when a message is sent
        private int chatNumber;

        public FormChat(int chatNumber)
        {
            InitializeComponent();
            this.chatNumber = chatNumber; //Store the unique chat number
            this.Text = "Chat " + chatNumber; //Set the form's title to the chat number
        }

        private void SendMessageButton_Click(object sender, EventArgs e)
        {
            string message = MessageTextBox.Text.Trim(); //Retrieves and trims the input number

            //Check if the message is not empty
            if (!string.IsNullOrEmpty(message) || message == "Message...")
            {
                //Add the sent message to the chat list box
                ChatListBox.Items.Add("You: " + message);
                MessageTextBox.Clear(); //Clear the message input box

                //Notify the main form that a message has been sent
                if (OnMessageSent != null)
                {
                    OnMessageSent(chatNumber, message);
                }

                //Simulate a bot response after a short delay (2.5 seconds)
                Timer timer = new Timer();
                timer.Interval = 2500; //Set the timer for 2.5 seconds
                timer.Tick += delegate
                {
                    timer.Stop(); //Stop the timer
                    timer.Dispose(); //Dispose the timer object
                    string response = GenerateResponse(message); //Generate a bot response based on the message
                    ChatListBox.Items.Add(String.Format("Chat{0}: ", chatNumber) + response); //Display the bot response in the chat list box

                    //Notify the main form of the bot's response
                    if (OnMessageSent != null)
                    {
                        OnMessageSent(chatNumber, response);
                    }
                };
                timer.Start(); //Start the timer
            }

            MessageTextBox.Text = "Message...";
        }

        private string GenerateResponse(string message)
        {
            message = message.ToLower(); //Normalize the message to lowercase

            //Dictionary of keyword responses: each key is an array of keywords, and each value is the corresponding response
            Dictionary<string[], string> keywordResponses = new Dictionary<string[], string>()
            {
                //Salutations
                { new string[] { "ciao", "salve", "buongiorno", "buonasera" }, "Ciao! Come posso aiutarti?" },

                //Emotional state
                { new string[] { "come stai", "come va", "tutto bene" }, "Sto bene, grazie! E tu?" },
                { new string[] { "sto male", "non bene", "triste", "depresso" }, "Mi dispiace sentirlo... Vuoi parlarne?" },

                //General inquiries
                { new string[] { "che fai", "cosa fai", "sei occupato" }, "Sto aspettando i tuoi messaggi!" },
                { new string[] { "chi sei", "come ti chiami", "sei un robot" }, "Sono il tuo assistente virtuale. Parliamo!" },

                //Gratitude
                { new string[] { "grazie", "ti ringrazio" }, "Di nulla! Sono qui per te." },

                //Farewell
                { new string[] { "addio", "ciao ciao", "a presto" }, "Arrivederci! Spero di sentirti presto." }
            };

            //Iterate through the keyword responses and match keywords to generate the appropriate response
            foreach (var entry in keywordResponses)
            {
                if (entry.Key.Any(keyword => message.Contains(keyword)))
                {
                    return entry.Value;
                }
            }

            //Default response if no keyword matches
            return "Interessante... dimmi di più!";
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void FormChat_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }

        private void MessageTextBox_Click(object sender, EventArgs e)
        {
            MessageTextBox.Clear();
        }
    }
}
