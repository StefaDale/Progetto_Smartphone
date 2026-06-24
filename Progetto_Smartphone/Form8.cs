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
    public partial class Form8 : Form
    {
        //Dictionary to store notes with title as key and content as value
        Dictionary<string, string> notes = new Dictionary<string, string>();

        //Instance of another form (FormSarloCoglione) used under a specific condition
        FormSarloCoglione FSC = new FormSarloCoglione();

        public Form8()
        {
            InitializeComponent();
        }

        private void CreateNote_Click(object sender, EventArgs e)
        {
            //Retrieve and trim the title and content of the note
            string title = TitlesNoteTextBox.Text.Trim();
            string content = NoteTextBox.Text.Trim();

            //Check if title or content is empty and show a warning
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(content) || title == "Title..." || content == "Text...")
            {
                MessageBox.Show("Insert a title and a text.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Check if the note title already exists in the dictionary
            if (!notes.ContainsKey(title))
            {
                notes.Add(title, content); //Add the note to the dictionary
                MessageBox.Show("Note successfully created", "Notes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                //Show error if the note already exists
                MessageBox.Show("A note already exists with this title", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Reset the textbox after creating the note
            TitlesNoteTextBox.Text = "Title...";
            NoteTextBox.Text = "Text...";

            AggiornaListaNote(); //Update the list of notes

            TitlesNoteTextBox.Text = "Title...";
            NoteTextBox.Text = "Text...";
        }

        private void DeleteNoteButton_Click(object sender, EventArgs e)
        {
            //Get the title of the note to delete
            string TitleToDelete = DeleteTitlesNoteTextBox.Text.Trim();

            //Check if title input is empty and show a warning
            if (string.IsNullOrEmpty(TitleToDelete) || TitleToDelete == "Title...")
            {
                MessageBox.Show("Enter the title of the note to be deleted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Try removing the note from the dictionary
            if (notes.Remove(TitleToDelete))
            {
                //Show success message if deletion is successful
                MessageBox.Show("Note successfully deleted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                //Show error if the note wasn't found
                MessageBox.Show("Note not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Reset the textbox after deleating the note
            DeleteTitlesNoteTextBox.Text = "Title...";

            AggiornaListaNote(); // Update the list of notes

            DeleteTitlesNoteTextBox.Text = "Title...";
        }

        //Method to update the list of notes displayed in the list box
        private void AggiornaListaNote()
        {
            NotesListBox.Items.Clear(); // Clear the existing list of notes
            foreach (var note in notes)
            {
                //Add each note to the list box in a formatted string
                NotesListBox.Items.Add(string.Format("{0}: {1}", note.Key, note.Value));

                //Special condition to display another form if a specific note is found
                if (note.Key == "SarloSei?" && note.Value == "UnCoglione!")
                {
                    FSC.Show(); //Show the form if the specific note is found
                }
            }
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form8_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }

        private void TitlesNoteTextBox_Click(object sender, EventArgs e)
        {
            TitlesNoteTextBox.Clear();
        }

        private void NoteTextBox_Click(object sender, EventArgs e)
        {
            NoteTextBox.Clear();
        }

        private void DeleteTitlesNoteTextBox_Click(object sender, EventArgs e)
        {
            DeleteTitlesNoteTextBox.Clear();
        }
    }
}
