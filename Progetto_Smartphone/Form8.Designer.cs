namespace Progetto_Smartphone
{
    partial class Form8
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form8));
            this.HideButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CreateNote = new System.Windows.Forms.Button();
            this.DeleteNoteButton = new System.Windows.Forms.Button();
            this.TitlesNoteTextBox = new System.Windows.Forms.TextBox();
            this.DeleteTitlesNoteTextBox = new System.Windows.Forms.TextBox();
            this.NoteTextBox = new System.Windows.Forms.TextBox();
            this.NotesListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // HideButton
            // 
            this.HideButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HideButton.Location = new System.Drawing.Point(94, 338);
            this.HideButton.Name = "HideButton";
            this.HideButton.Size = new System.Drawing.Size(33, 33);
            this.HideButton.TabIndex = 24;
            this.HideButton.Text = "O";
            this.HideButton.UseVisualStyleBackColor = true;
            this.HideButton.Click += new System.EventHandler(this.HideButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(60, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 40);
            this.label1.TabIndex = 25;
            this.label1.Text = "Note";
            // 
            // CreateNote
            // 
            this.CreateNote.Location = new System.Drawing.Point(22, 52);
            this.CreateNote.Name = "CreateNote";
            this.CreateNote.Size = new System.Drawing.Size(75, 23);
            this.CreateNote.TabIndex = 26;
            this.CreateNote.Text = "Crea Nota";
            this.CreateNote.UseVisualStyleBackColor = true;
            this.CreateNote.Click += new System.EventHandler(this.CreateNote_Click);
            // 
            // DeleteNoteButton
            // 
            this.DeleteNoteButton.Location = new System.Drawing.Point(135, 52);
            this.DeleteNoteButton.Name = "DeleteNoteButton";
            this.DeleteNoteButton.Size = new System.Drawing.Size(75, 23);
            this.DeleteNoteButton.TabIndex = 27;
            this.DeleteNoteButton.Text = "Elimina Nota";
            this.DeleteNoteButton.UseVisualStyleBackColor = true;
            this.DeleteNoteButton.Click += new System.EventHandler(this.DeleteNoteButton_Click);
            // 
            // TitlesNoteTextBox
            // 
            this.TitlesNoteTextBox.Location = new System.Drawing.Point(12, 81);
            this.TitlesNoteTextBox.Name = "TitlesNoteTextBox";
            this.TitlesNoteTextBox.Size = new System.Drawing.Size(100, 20);
            this.TitlesNoteTextBox.TabIndex = 28;
            this.TitlesNoteTextBox.Text = "Title...";
            this.TitlesNoteTextBox.Click += new System.EventHandler(this.TitlesNoteTextBox_Click);
            // 
            // DeleteTitlesNoteTextBox
            // 
            this.DeleteTitlesNoteTextBox.Location = new System.Drawing.Point(118, 81);
            this.DeleteTitlesNoteTextBox.Name = "DeleteTitlesNoteTextBox";
            this.DeleteTitlesNoteTextBox.Size = new System.Drawing.Size(100, 20);
            this.DeleteTitlesNoteTextBox.TabIndex = 29;
            this.DeleteTitlesNoteTextBox.Text = "Title...";
            this.DeleteTitlesNoteTextBox.Click += new System.EventHandler(this.DeleteTitlesNoteTextBox_Click);
            // 
            // NoteTextBox
            // 
            this.NoteTextBox.Location = new System.Drawing.Point(12, 107);
            this.NoteTextBox.Multiline = true;
            this.NoteTextBox.Name = "NoteTextBox";
            this.NoteTextBox.Size = new System.Drawing.Size(100, 34);
            this.NoteTextBox.TabIndex = 30;
            this.NoteTextBox.Text = "Text...";
            this.NoteTextBox.Click += new System.EventHandler(this.NoteTextBox_Click);
            // 
            // NotesListBox
            // 
            this.NotesListBox.FormattingEnabled = true;
            this.NotesListBox.Location = new System.Drawing.Point(12, 147);
            this.NotesListBox.Name = "NotesListBox";
            this.NotesListBox.Size = new System.Drawing.Size(198, 108);
            this.NotesListBox.TabIndex = 31;
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 383);
            this.Controls.Add(this.NotesListBox);
            this.Controls.Add(this.NoteTextBox);
            this.Controls.Add(this.DeleteTitlesNoteTextBox);
            this.Controls.Add(this.TitlesNoteTextBox);
            this.Controls.Add(this.DeleteNoteButton);
            this.Controls.Add(this.CreateNote);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.HideButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form8";
            this.Text = "Note";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form8_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button HideButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CreateNote;
        private System.Windows.Forms.Button DeleteNoteButton;
        private System.Windows.Forms.TextBox TitlesNoteTextBox;
        private System.Windows.Forms.TextBox DeleteTitlesNoteTextBox;
        private System.Windows.Forms.TextBox NoteTextBox;
        private System.Windows.Forms.ListBox NotesListBox;
    }
}