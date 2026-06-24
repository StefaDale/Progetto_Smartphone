namespace Progetto_Smartphone
{
    partial class Form5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.label1 = new System.Windows.Forms.Label();
            this.SearchNameTextBox = new System.Windows.Forms.TextBox();
            this.SearchContactButton = new System.Windows.Forms.Button();
            this.AddContactButton = new System.Windows.Forms.Button();
            this.AddNameTextBox = new System.Windows.Forms.TextBox();
            this.RemoveContactButton = new System.Windows.Forms.Button();
            this.RemoveNameContactTextBox = new System.Windows.Forms.TextBox();
            this.HideButton = new System.Windows.Forms.Button();
            this.AddNumberTextBox = new System.Windows.Forms.TextBox();
            this.PhoneBookListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Phonebook";
            // 
            // SearchNameTextBox
            // 
            this.SearchNameTextBox.Location = new System.Drawing.Point(12, 52);
            this.SearchNameTextBox.Name = "SearchNameTextBox";
            this.SearchNameTextBox.Size = new System.Drawing.Size(90, 20);
            this.SearchNameTextBox.TabIndex = 1;
            this.SearchNameTextBox.Text = "Name...";
            this.SearchNameTextBox.Click += new System.EventHandler(this.SearchNameTextBox_Click);
            // 
            // SearchContactButton
            // 
            this.SearchContactButton.Location = new System.Drawing.Point(108, 52);
            this.SearchContactButton.Name = "SearchContactButton";
            this.SearchContactButton.Size = new System.Drawing.Size(102, 23);
            this.SearchContactButton.TabIndex = 2;
            this.SearchContactButton.Text = "Ricerca Contatto";
            this.SearchContactButton.UseVisualStyleBackColor = true;
            this.SearchContactButton.Click += new System.EventHandler(this.SearchContactButton_Click);
            // 
            // AddContactButton
            // 
            this.AddContactButton.Location = new System.Drawing.Point(108, 110);
            this.AddContactButton.Name = "AddContactButton";
            this.AddContactButton.Size = new System.Drawing.Size(102, 23);
            this.AddContactButton.TabIndex = 0;
            this.AddContactButton.Text = "Aggiungi Contatto";
            this.AddContactButton.UseVisualStyleBackColor = true;
            this.AddContactButton.Click += new System.EventHandler(this.AddContactButton_Click);
            // 
            // AddNameTextBox
            // 
            this.AddNameTextBox.Location = new System.Drawing.Point(12, 110);
            this.AddNameTextBox.Name = "AddNameTextBox";
            this.AddNameTextBox.Size = new System.Drawing.Size(90, 20);
            this.AddNameTextBox.TabIndex = 3;
            this.AddNameTextBox.Text = "Name...";
            this.AddNameTextBox.Click += new System.EventHandler(this.AddNameTextBox_Click);
            // 
            // RemoveContactButton
            // 
            this.RemoveContactButton.Location = new System.Drawing.Point(108, 81);
            this.RemoveContactButton.Name = "RemoveContactButton";
            this.RemoveContactButton.Size = new System.Drawing.Size(102, 23);
            this.RemoveContactButton.TabIndex = 6;
            this.RemoveContactButton.Text = "Rimuovi Contatto";
            this.RemoveContactButton.UseVisualStyleBackColor = true;
            this.RemoveContactButton.Click += new System.EventHandler(this.RemoveContactButton_Click);
            // 
            // RemoveNameContactTextBox
            // 
            this.RemoveNameContactTextBox.Location = new System.Drawing.Point(12, 81);
            this.RemoveNameContactTextBox.Name = "RemoveNameContactTextBox";
            this.RemoveNameContactTextBox.Size = new System.Drawing.Size(90, 20);
            this.RemoveNameContactTextBox.TabIndex = 5;
            this.RemoveNameContactTextBox.Text = "Name...";
            this.RemoveNameContactTextBox.Click += new System.EventHandler(this.RemoveNameContactTextBox_Click);
            // 
            // HideButton
            // 
            this.HideButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HideButton.Location = new System.Drawing.Point(94, 338);
            this.HideButton.Name = "HideButton";
            this.HideButton.Size = new System.Drawing.Size(33, 33);
            this.HideButton.TabIndex = 19;
            this.HideButton.Text = "O";
            this.HideButton.UseVisualStyleBackColor = true;
            this.HideButton.Click += new System.EventHandler(this.HideButton_Click);
            // 
            // AddNumberTextBox
            // 
            this.AddNumberTextBox.Location = new System.Drawing.Point(12, 136);
            this.AddNumberTextBox.Name = "AddNumberTextBox";
            this.AddNumberTextBox.Size = new System.Drawing.Size(90, 20);
            this.AddNumberTextBox.TabIndex = 20;
            this.AddNumberTextBox.Text = "Number...";
            this.AddNumberTextBox.Click += new System.EventHandler(this.AddNumberTextBox_Click);
            this.AddNumberTextBox.TextChanged += new System.EventHandler(this.AddNumberTextBox_TextChanged);
            this.AddNumberTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.AddNumberTextBox_KeyPress);
            // 
            // PhoneBookListBox
            // 
            this.PhoneBookListBox.FormattingEnabled = true;
            this.PhoneBookListBox.Location = new System.Drawing.Point(12, 162);
            this.PhoneBookListBox.Name = "PhoneBookListBox";
            this.PhoneBookListBox.Size = new System.Drawing.Size(198, 121);
            this.PhoneBookListBox.TabIndex = 21;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 383);
            this.Controls.Add(this.PhoneBookListBox);
            this.Controls.Add(this.AddNumberTextBox);
            this.Controls.Add(this.HideButton);
            this.Controls.Add(this.RemoveContactButton);
            this.Controls.Add(this.RemoveNameContactTextBox);
            this.Controls.Add(this.AddContactButton);
            this.Controls.Add(this.AddNameTextBox);
            this.Controls.Add(this.SearchContactButton);
            this.Controls.Add(this.SearchNameTextBox);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form5";
            this.Text = "Phonebook";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form5_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox SearchNameTextBox;
        private System.Windows.Forms.Button SearchContactButton;
        private System.Windows.Forms.Button AddContactButton;
        private System.Windows.Forms.TextBox AddNameTextBox;
        private System.Windows.Forms.Button RemoveContactButton;
        private System.Windows.Forms.TextBox RemoveNameContactTextBox;
        private System.Windows.Forms.Button HideButton;
        private System.Windows.Forms.TextBox AddNumberTextBox;
        private System.Windows.Forms.ListBox PhoneBookListBox;
    }
}