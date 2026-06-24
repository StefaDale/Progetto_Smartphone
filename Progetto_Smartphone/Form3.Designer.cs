namespace Progetto_Smartphone
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.label1 = new System.Windows.Forms.Label();
            this.ReminderTitleLabel = new System.Windows.Forms.Label();
            this.HideButton = new System.Windows.Forms.Button();
            this.AddReminderButton = new System.Windows.Forms.Button();
            this.ReminderTextBox = new System.Windows.Forms.TextBox();
            this.ReminderListBox = new System.Windows.Forms.ListBox();
            this.DeleteReminderButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(-2, 58);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 40);
            this.label1.TabIndex = 10;
            this.label1.Text = "Calendar";
            // 
            // ReminderTitleLabel
            // 
            this.ReminderTitleLabel.AutoSize = true;
            this.ReminderTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReminderTitleLabel.Location = new System.Drawing.Point(4, 226);
            this.ReminderTitleLabel.Name = "ReminderTitleLabel";
            this.ReminderTitleLabel.Size = new System.Drawing.Size(111, 22);
            this.ReminderTitleLabel.TabIndex = 11;
            this.ReminderTitleLabel.Text = "Promemoria:";
            // 
            // HideButton
            // 
            this.HideButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HideButton.Location = new System.Drawing.Point(94, 338);
            this.HideButton.Name = "HideButton";
            this.HideButton.Size = new System.Drawing.Size(33, 33);
            this.HideButton.TabIndex = 18;
            this.HideButton.Text = "O";
            this.HideButton.UseVisualStyleBackColor = true;
            this.HideButton.Click += new System.EventHandler(this.HideButton_Click);
            // 
            // AddReminderButton
            // 
            this.AddReminderButton.Location = new System.Drawing.Point(121, 226);
            this.AddReminderButton.Name = "AddReminderButton";
            this.AddReminderButton.Size = new System.Drawing.Size(89, 22);
            this.AddReminderButton.TabIndex = 20;
            this.AddReminderButton.Text = "Add Reminder";
            this.AddReminderButton.UseVisualStyleBackColor = true;
            this.AddReminderButton.Click += new System.EventHandler(this.AddReminderButton_Click);
            // 
            // ReminderTextBox
            // 
            this.ReminderTextBox.Location = new System.Drawing.Point(121, 250);
            this.ReminderTextBox.Name = "ReminderTextBox";
            this.ReminderTextBox.Size = new System.Drawing.Size(100, 20);
            this.ReminderTextBox.TabIndex = 21;
            this.ReminderTextBox.Text = "Title...";
            this.ReminderTextBox.Click += new System.EventHandler(this.ReminderTextBox_Click);
            // 
            // ReminderListBox
            // 
            this.ReminderListBox.FormattingEnabled = true;
            this.ReminderListBox.Location = new System.Drawing.Point(8, 251);
            this.ReminderListBox.Name = "ReminderListBox";
            this.ReminderListBox.Size = new System.Drawing.Size(104, 69);
            this.ReminderListBox.TabIndex = 22;
            // 
            // DeleteReminderButton
            // 
            this.DeleteReminderButton.Location = new System.Drawing.Point(121, 276);
            this.DeleteReminderButton.Name = "DeleteReminderButton";
            this.DeleteReminderButton.Size = new System.Drawing.Size(100, 22);
            this.DeleteReminderButton.TabIndex = 23;
            this.DeleteReminderButton.Text = "Delete Reminder";
            this.DeleteReminderButton.UseVisualStyleBackColor = true;
            this.DeleteReminderButton.Click += new System.EventHandler(this.DeleteReminderButton_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 383);
            this.Controls.Add(this.DeleteReminderButton);
            this.Controls.Add(this.ReminderListBox);
            this.Controls.Add(this.ReminderTextBox);
            this.Controls.Add(this.AddReminderButton);
            this.Controls.Add(this.HideButton);
            this.Controls.Add(this.ReminderTitleLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.monthCalendar1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form3";
            this.Text = "Calendar";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form3_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label ReminderTitleLabel;
        private System.Windows.Forms.Button HideButton;
        private System.Windows.Forms.Button AddReminderButton;
        private System.Windows.Forms.TextBox ReminderTextBox;
        private System.Windows.Forms.ListBox ReminderListBox;
        private System.Windows.Forms.Button DeleteReminderButton;

    }
}