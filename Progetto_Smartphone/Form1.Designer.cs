namespace Progetto_Smartphone
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.OnOffButton = new System.Windows.Forms.Button();
            this.VolumeUpButton = new System.Windows.Forms.Button();
            this.VolumeDownButton = new System.Windows.Forms.Button();
            this.VolumeBar = new System.Windows.Forms.ProgressBar();
            this.VolumeLabel = new System.Windows.Forms.Label();
            this.CalculatorButton = new System.Windows.Forms.Button();
            this.ChatButton = new System.Windows.Forms.Button();
            this.CalendarButton = new System.Windows.Forms.Button();
            this.PhonebookButton = new System.Windows.Forms.Button();
            this.MusicButton = new System.Windows.Forms.Button();
            this.SettingsButton = new System.Windows.Forms.Button();
            this.NoteButton = new System.Windows.Forms.Button();
            this.MailButton = new System.Windows.Forms.Button();
            this.ScreenOffPic = new System.Windows.Forms.PictureBox();
            this.TimeLabel = new System.Windows.Forms.Label();
            this.BatteryLabel = new System.Windows.Forms.Label();
            this.StartRechargeButton = new System.Windows.Forms.Button();
            this.StopRechargeButton = new System.Windows.Forms.Button();
            this.ClockButton = new System.Windows.Forms.Button();
            this.MobileDataPictureBox = new System.Windows.Forms.PictureBox();
            this.WirelessPictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ScreenOffPic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MobileDataPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.WirelessPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // OnOffButton
            // 
            this.OnOffButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("OnOffButton.BackgroundImage")));
            this.OnOffButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.OnOffButton.Location = new System.Drawing.Point(198, 2);
            this.OnOffButton.Name = "OnOffButton";
            this.OnOffButton.Size = new System.Drawing.Size(23, 23);
            this.OnOffButton.TabIndex = 0;
            this.OnOffButton.UseVisualStyleBackColor = true;
            this.OnOffButton.Click += new System.EventHandler(this.OnOffButton_Click);
            // 
            // VolumeUpButton
            // 
            this.VolumeUpButton.Location = new System.Drawing.Point(198, 36);
            this.VolumeUpButton.Name = "VolumeUpButton";
            this.VolumeUpButton.Size = new System.Drawing.Size(23, 23);
            this.VolumeUpButton.TabIndex = 1;
            this.VolumeUpButton.Text = "+";
            this.VolumeUpButton.UseVisualStyleBackColor = true;
            this.VolumeUpButton.Click += new System.EventHandler(this.VolumeUpButton_Click);
            // 
            // VolumeDownButton
            // 
            this.VolumeDownButton.Location = new System.Drawing.Point(198, 59);
            this.VolumeDownButton.Name = "VolumeDownButton";
            this.VolumeDownButton.Size = new System.Drawing.Size(23, 23);
            this.VolumeDownButton.TabIndex = 2;
            this.VolumeDownButton.Text = "-";
            this.VolumeDownButton.UseVisualStyleBackColor = true;
            this.VolumeDownButton.Click += new System.EventHandler(this.VolumeDownButton_Click);
            // 
            // VolumeBar
            // 
            this.VolumeBar.Location = new System.Drawing.Point(52, 363);
            this.VolumeBar.Name = "VolumeBar";
            this.VolumeBar.Size = new System.Drawing.Size(100, 10);
            this.VolumeBar.TabIndex = 4;
            this.VolumeBar.Value = 50;
            // 
            // VolumeLabel
            // 
            this.VolumeLabel.AutoSize = true;
            this.VolumeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VolumeLabel.Location = new System.Drawing.Point(81, 347);
            this.VolumeLabel.Name = "VolumeLabel";
            this.VolumeLabel.Size = new System.Drawing.Size(45, 13);
            this.VolumeLabel.TabIndex = 5;
            this.VolumeLabel.Text = "Volume:";
            // 
            // CalculatorButton
            // 
            this.CalculatorButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("CalculatorButton.BackgroundImage")));
            this.CalculatorButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.CalculatorButton.Location = new System.Drawing.Point(12, 59);
            this.CalculatorButton.Name = "CalculatorButton";
            this.CalculatorButton.Size = new System.Drawing.Size(40, 40);
            this.CalculatorButton.TabIndex = 9;
            this.CalculatorButton.UseVisualStyleBackColor = true;
            this.CalculatorButton.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // ChatButton
            // 
            this.ChatButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ChatButton.BackgroundImage")));
            this.ChatButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ChatButton.Location = new System.Drawing.Point(62, 59);
            this.ChatButton.Name = "ChatButton";
            this.ChatButton.Size = new System.Drawing.Size(40, 40);
            this.ChatButton.TabIndex = 10;
            this.ChatButton.UseVisualStyleBackColor = true;
            this.ChatButton.Click += new System.EventHandler(this.ChatButton_Click);
            // 
            // CalendarButton
            // 
            this.CalendarButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("CalendarButton.BackgroundImage")));
            this.CalendarButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CalendarButton.Location = new System.Drawing.Point(112, 59);
            this.CalendarButton.Name = "CalendarButton";
            this.CalendarButton.Size = new System.Drawing.Size(40, 40);
            this.CalendarButton.TabIndex = 11;
            this.CalendarButton.UseVisualStyleBackColor = true;
            this.CalendarButton.Click += new System.EventHandler(this.CalendarButton_Click);
            // 
            // PhonebookButton
            // 
            this.PhonebookButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PhonebookButton.BackgroundImage")));
            this.PhonebookButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PhonebookButton.Location = new System.Drawing.Point(12, 115);
            this.PhonebookButton.Name = "PhonebookButton";
            this.PhonebookButton.Size = new System.Drawing.Size(40, 40);
            this.PhonebookButton.TabIndex = 12;
            this.PhonebookButton.UseVisualStyleBackColor = true;
            this.PhonebookButton.Click += new System.EventHandler(this.PhonebookButton_Click);
            // 
            // MusicButton
            // 
            this.MusicButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("MusicButton.BackgroundImage")));
            this.MusicButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MusicButton.Location = new System.Drawing.Point(62, 171);
            this.MusicButton.Name = "MusicButton";
            this.MusicButton.Size = new System.Drawing.Size(40, 40);
            this.MusicButton.TabIndex = 13;
            this.MusicButton.UseVisualStyleBackColor = true;
            this.MusicButton.Click += new System.EventHandler(this.MusicButton_Click);
            // 
            // SettingsButton
            // 
            this.SettingsButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SettingsButton.BackgroundImage")));
            this.SettingsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SettingsButton.Location = new System.Drawing.Point(62, 115);
            this.SettingsButton.Name = "SettingsButton";
            this.SettingsButton.Size = new System.Drawing.Size(40, 40);
            this.SettingsButton.TabIndex = 14;
            this.SettingsButton.UseVisualStyleBackColor = true;
            this.SettingsButton.Click += new System.EventHandler(this.SettingsButton_Click);
            // 
            // NoteButton
            // 
            this.NoteButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("NoteButton.BackgroundImage")));
            this.NoteButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.NoteButton.Location = new System.Drawing.Point(12, 171);
            this.NoteButton.Name = "NoteButton";
            this.NoteButton.Size = new System.Drawing.Size(40, 40);
            this.NoteButton.TabIndex = 16;
            this.NoteButton.UseVisualStyleBackColor = true;
            this.NoteButton.Click += new System.EventHandler(this.NoteButton_Click);
            // 
            // MailButton
            // 
            this.MailButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("MailButton.BackgroundImage")));
            this.MailButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MailButton.Cursor = System.Windows.Forms.Cursors.Default;
            this.MailButton.Location = new System.Drawing.Point(112, 115);
            this.MailButton.Name = "MailButton";
            this.MailButton.Size = new System.Drawing.Size(40, 40);
            this.MailButton.TabIndex = 15;
            this.MailButton.UseVisualStyleBackColor = true;
            this.MailButton.Click += new System.EventHandler(this.MailButton_Click);
            // 
            // ScreenOffPic
            // 
            this.ScreenOffPic.Image = ((System.Drawing.Image)(resources.GetObject("ScreenOffPic.Image")));
            this.ScreenOffPic.Location = new System.Drawing.Point(-7, -14);
            this.ScreenOffPic.Name = "ScreenOffPic";
            this.ScreenOffPic.Size = new System.Drawing.Size(243, 403);
            this.ScreenOffPic.TabIndex = 22;
            this.ScreenOffPic.TabStop = false;
            // 
            // TimeLabel
            // 
            this.TimeLabel.Location = new System.Drawing.Point(49, 3);
            this.TimeLabel.Name = "TimeLabel";
            this.TimeLabel.Size = new System.Drawing.Size(123, 13);
            this.TimeLabel.TabIndex = 0;
            this.TimeLabel.Text = "Ora";
            // 
            // BatteryLabel
            // 
            this.BatteryLabel.Location = new System.Drawing.Point(167, 3);
            this.BatteryLabel.Name = "BatteryLabel";
            this.BatteryLabel.Size = new System.Drawing.Size(25, 13);
            this.BatteryLabel.TabIndex = 23;
            this.BatteryLabel.Text = "100";
            // 
            // StartRechargeButton
            // 
            this.StartRechargeButton.Location = new System.Drawing.Point(12, 263);
            this.StartRechargeButton.Name = "StartRechargeButton";
            this.StartRechargeButton.Size = new System.Drawing.Size(86, 45);
            this.StartRechargeButton.TabIndex = 24;
            this.StartRechargeButton.Text = "Recharge Device";
            this.StartRechargeButton.UseVisualStyleBackColor = true;
            this.StartRechargeButton.Click += new System.EventHandler(this.RechargeButton_Click);
            // 
            // StopRechargeButton
            // 
            this.StopRechargeButton.Enabled = false;
            this.StopRechargeButton.Location = new System.Drawing.Point(112, 263);
            this.StopRechargeButton.Name = "StopRechargeButton";
            this.StopRechargeButton.Size = new System.Drawing.Size(86, 45);
            this.StopRechargeButton.TabIndex = 25;
            this.StopRechargeButton.Text = "Stop Recharging";
            this.StopRechargeButton.UseVisualStyleBackColor = true;
            this.StopRechargeButton.Visible = false;
            this.StopRechargeButton.Click += new System.EventHandler(this.StopRechargeButton_Click);
            // 
            // ClockButton
            // 
            this.ClockButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ClockButton.BackgroundImage")));
            this.ClockButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClockButton.Location = new System.Drawing.Point(112, 171);
            this.ClockButton.Name = "ClockButton";
            this.ClockButton.Size = new System.Drawing.Size(40, 40);
            this.ClockButton.TabIndex = 26;
            this.ClockButton.UseVisualStyleBackColor = true;
            this.ClockButton.Click += new System.EventHandler(this.ClockButton_Click);
            // 
            // MobileDataPictureBox
            // 
            this.MobileDataPictureBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("MobileDataPictureBox.BackgroundImage")));
            this.MobileDataPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MobileDataPictureBox.Location = new System.Drawing.Point(3, 2);
            this.MobileDataPictureBox.Name = "MobileDataPictureBox";
            this.MobileDataPictureBox.Size = new System.Drawing.Size(19, 23);
            this.MobileDataPictureBox.TabIndex = 27;
            this.MobileDataPictureBox.TabStop = false;
            // 
            // WirelessPictureBox
            // 
            this.WirelessPictureBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("WirelessPictureBox.BackgroundImage")));
            this.WirelessPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.WirelessPictureBox.Location = new System.Drawing.Point(26, 2);
            this.WirelessPictureBox.Name = "WirelessPictureBox";
            this.WirelessPictureBox.Size = new System.Drawing.Size(19, 23);
            this.WirelessPictureBox.TabIndex = 28;
            this.WirelessPictureBox.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RoyalBlue;
            this.ClientSize = new System.Drawing.Size(222, 383);
            this.Controls.Add(this.OnOffButton);
            this.Controls.Add(this.ScreenOffPic);
            this.Controls.Add(this.WirelessPictureBox);
            this.Controls.Add(this.MobileDataPictureBox);
            this.Controls.Add(this.ClockButton);
            this.Controls.Add(this.StopRechargeButton);
            this.Controls.Add(this.BatteryLabel);
            this.Controls.Add(this.StartRechargeButton);
            this.Controls.Add(this.NoteButton);
            this.Controls.Add(this.MailButton);
            this.Controls.Add(this.SettingsButton);
            this.Controls.Add(this.MusicButton);
            this.Controls.Add(this.PhonebookButton);
            this.Controls.Add(this.CalendarButton);
            this.Controls.Add(this.ChatButton);
            this.Controls.Add(this.CalculatorButton);
            this.Controls.Add(this.VolumeLabel);
            this.Controls.Add(this.VolumeBar);
            this.Controls.Add(this.VolumeDownButton);
            this.Controls.Add(this.VolumeUpButton);
            this.Controls.Add(this.TimeLabel);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Smartphone";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ScreenOffPic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MobileDataPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.WirelessPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button OnOffButton;
        private System.Windows.Forms.Button VolumeUpButton;
        private System.Windows.Forms.Button VolumeDownButton;
        private System.Windows.Forms.ProgressBar VolumeBar;
        private System.Windows.Forms.Label VolumeLabel;
        private System.Windows.Forms.Button CalculatorButton;
        private System.Windows.Forms.Button ChatButton;
        private System.Windows.Forms.Button CalendarButton;
        private System.Windows.Forms.Button PhonebookButton;
        private System.Windows.Forms.Button MusicButton;
        private System.Windows.Forms.Button SettingsButton;
        private System.Windows.Forms.Button NoteButton;
        private System.Windows.Forms.Button MailButton;
        private System.Windows.Forms.PictureBox ScreenOffPic;
        private System.Windows.Forms.Label TimeLabel;
        private System.Windows.Forms.Label BatteryLabel;
        private System.Windows.Forms.Button StartRechargeButton;
        private System.Windows.Forms.Button StopRechargeButton;
        private System.Windows.Forms.Button ClockButton;
        public System.Windows.Forms.PictureBox MobileDataPictureBox;
        public System.Windows.Forms.PictureBox WirelessPictureBox;
    }
}

