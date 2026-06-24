namespace Progetto_Smartphone
{
    partial class Form6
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            this.HideButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.PauseStartButton = new System.Windows.Forms.Button();
            this.NextPlayButton = new System.Windows.Forms.Button();
            this.PreviousPlayButton = new System.Windows.Forms.Button();
            this.PlayerStatusLabel = new System.Windows.Forms.Label();
            this.TenSecUpButton = new System.Windows.Forms.Button();
            this.TenSecDownButton = new System.Windows.Forms.Button();
            this.ShuffleButton = new System.Windows.Forms.Button();
            this.MusicLabel = new System.Windows.Forms.Label();
            this.AddMusicButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // HideButton
            // 
            this.HideButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HideButton.Location = new System.Drawing.Point(94, 338);
            this.HideButton.Name = "HideButton";
            this.HideButton.Size = new System.Drawing.Size(33, 33);
            this.HideButton.TabIndex = 20;
            this.HideButton.Text = "O";
            this.HideButton.UseVisualStyleBackColor = true;
            this.HideButton.Click += new System.EventHandler(this.HideButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 40);
            this.label1.TabIndex = 21;
            this.label1.Text = "Music";
            // 
            // PauseStartButton
            // 
            this.PauseStartButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PauseStartButton.BackgroundImage")));
            this.PauseStartButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PauseStartButton.Location = new System.Drawing.Point(85, 162);
            this.PauseStartButton.Name = "PauseStartButton";
            this.PauseStartButton.Size = new System.Drawing.Size(33, 33);
            this.PauseStartButton.TabIndex = 23;
            this.PauseStartButton.UseVisualStyleBackColor = true;
            this.PauseStartButton.Click += new System.EventHandler(this.PauseStartButton_Click);
            // 
            // NextPlayButton
            // 
            this.NextPlayButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.NextPlayButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NextPlayButton.Location = new System.Drawing.Point(124, 162);
            this.NextPlayButton.Name = "NextPlayButton";
            this.NextPlayButton.Size = new System.Drawing.Size(33, 33);
            this.NextPlayButton.TabIndex = 24;
            this.NextPlayButton.Text = ">>";
            this.NextPlayButton.UseVisualStyleBackColor = true;
            this.NextPlayButton.Click += new System.EventHandler(this.NextPlayButton_Click);
            // 
            // PreviousPlayButton
            // 
            this.PreviousPlayButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PreviousPlayButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PreviousPlayButton.Location = new System.Drawing.Point(48, 162);
            this.PreviousPlayButton.Name = "PreviousPlayButton";
            this.PreviousPlayButton.Size = new System.Drawing.Size(33, 33);
            this.PreviousPlayButton.TabIndex = 25;
            this.PreviousPlayButton.Text = "<<";
            this.PreviousPlayButton.UseVisualStyleBackColor = true;
            this.PreviousPlayButton.Click += new System.EventHandler(this.PreviousPlayButton_Click);
            // 
            // PlayerStatusLabel
            // 
            this.PlayerStatusLabel.AutoSize = true;
            this.PlayerStatusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerStatusLabel.Location = new System.Drawing.Point(87, 198);
            this.PlayerStatusLabel.Name = "PlayerStatusLabel";
            this.PlayerStatusLabel.Size = new System.Drawing.Size(30, 15);
            this.PlayerStatusLabel.TabIndex = 26;
            this.PlayerStatusLabel.Text = "Play";
            // 
            // TenSecUpButton
            // 
            this.TenSecUpButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("TenSecUpButton.BackgroundImage")));
            this.TenSecUpButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.TenSecUpButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TenSecUpButton.Location = new System.Drawing.Point(163, 162);
            this.TenSecUpButton.Name = "TenSecUpButton";
            this.TenSecUpButton.Size = new System.Drawing.Size(33, 33);
            this.TenSecUpButton.TabIndex = 27;
            this.TenSecUpButton.UseVisualStyleBackColor = true;
            this.TenSecUpButton.Click += new System.EventHandler(this.TenSecUpButton_Click);
            // 
            // TenSecDownButton
            // 
            this.TenSecDownButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("TenSecDownButton.BackgroundImage")));
            this.TenSecDownButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.TenSecDownButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TenSecDownButton.Location = new System.Drawing.Point(9, 162);
            this.TenSecDownButton.Name = "TenSecDownButton";
            this.TenSecDownButton.Size = new System.Drawing.Size(33, 33);
            this.TenSecDownButton.TabIndex = 28;
            this.TenSecDownButton.UseVisualStyleBackColor = true;
            this.TenSecDownButton.Click += new System.EventHandler(this.TenSecDownButton_Click);
            // 
            // ShuffleButton
            // 
            this.ShuffleButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ShuffleButton.BackgroundImage")));
            this.ShuffleButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ShuffleButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShuffleButton.Location = new System.Drawing.Point(9, 201);
            this.ShuffleButton.Name = "ShuffleButton";
            this.ShuffleButton.Size = new System.Drawing.Size(33, 33);
            this.ShuffleButton.TabIndex = 29;
            this.ShuffleButton.UseVisualStyleBackColor = true;
            this.ShuffleButton.Click += new System.EventHandler(this.ShuffleButton_Click);
            // 
            // MusicLabel
            // 
            this.MusicLabel.AutoSize = true;
            this.MusicLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MusicLabel.Location = new System.Drawing.Point(43, 71);
            this.MusicLabel.Name = "MusicLabel";
            this.MusicLabel.Size = new System.Drawing.Size(0, 26);
            this.MusicLabel.TabIndex = 30;
            // 
            // AddMusicButton
            // 
            this.AddMusicButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.AddMusicButton.Location = new System.Drawing.Point(9, 240);
            this.AddMusicButton.Name = "AddMusicButton";
            this.AddMusicButton.Size = new System.Drawing.Size(72, 39);
            this.AddMusicButton.TabIndex = 31;
            this.AddMusicButton.Text = "Add Music";
            this.AddMusicButton.UseVisualStyleBackColor = true;
            this.AddMusicButton.Click += new System.EventHandler(this.AddMusicButton_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 383);
            this.Controls.Add(this.AddMusicButton);
            this.Controls.Add(this.MusicLabel);
            this.Controls.Add(this.ShuffleButton);
            this.Controls.Add(this.TenSecDownButton);
            this.Controls.Add(this.TenSecUpButton);
            this.Controls.Add(this.PlayerStatusLabel);
            this.Controls.Add(this.PreviousPlayButton);
            this.Controls.Add(this.NextPlayButton);
            this.Controls.Add(this.PauseStartButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.HideButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form6";
            this.Text = "Music";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form6_FormClosing);
            this.Load += new System.EventHandler(this.Form6_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button HideButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button PauseStartButton;
        private System.Windows.Forms.Button NextPlayButton;
        private System.Windows.Forms.Button PreviousPlayButton;
        private System.Windows.Forms.Label PlayerStatusLabel;
        private System.Windows.Forms.Button TenSecUpButton;
        private System.Windows.Forms.Button TenSecDownButton;
        private System.Windows.Forms.Button ShuffleButton;
        private System.Windows.Forms.Label MusicLabel;
        private System.Windows.Forms.Button AddMusicButton;
    }
}