namespace Progetto_Smartphone
{
    partial class Form9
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            this.HideButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.NewYorkLabel = new System.Windows.Forms.Label();
            this.TokyoLabel = new System.Windows.Forms.Label();
            this.WashingtonDCLabel = new System.Windows.Forms.Label();
            this.HongKongLabel = new System.Windows.Forms.Label();
            this.LondonLabel = new System.Windows.Forms.Label();
            this.RomeLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // HideButton
            // 
            this.HideButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HideButton.Location = new System.Drawing.Point(94, 338);
            this.HideButton.Name = "HideButton";
            this.HideButton.Size = new System.Drawing.Size(33, 33);
            this.HideButton.TabIndex = 25;
            this.HideButton.Text = "O";
            this.HideButton.UseVisualStyleBackColor = true;
            this.HideButton.Click += new System.EventHandler(this.HideButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(48, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 40);
            this.label1.TabIndex = 26;
            this.label1.Text = "Clock";
            // 
            // NewYorkLabel
            // 
            this.NewYorkLabel.AutoSize = true;
            this.NewYorkLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NewYorkLabel.Location = new System.Drawing.Point(-1, 91);
            this.NewYorkLabel.Name = "NewYorkLabel";
            this.NewYorkLabel.Size = new System.Drawing.Size(102, 25);
            this.NewYorkLabel.TabIndex = 28;
            this.NewYorkLabel.Text = "New York:";
            // 
            // TokyoLabel
            // 
            this.TokyoLabel.AutoSize = true;
            this.TokyoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TokyoLabel.Location = new System.Drawing.Point(-1, 127);
            this.TokyoLabel.Name = "TokyoLabel";
            this.TokyoLabel.Size = new System.Drawing.Size(73, 25);
            this.TokyoLabel.TabIndex = 29;
            this.TokyoLabel.Text = "Tokyo:";
            // 
            // WashingtonDCLabel
            // 
            this.WashingtonDCLabel.AutoSize = true;
            this.WashingtonDCLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WashingtonDCLabel.Location = new System.Drawing.Point(-1, 164);
            this.WashingtonDCLabel.Name = "WashingtonDCLabel";
            this.WashingtonDCLabel.Size = new System.Drawing.Size(146, 24);
            this.WashingtonDCLabel.TabIndex = 31;
            this.WashingtonDCLabel.Text = "Washington DC:";
            // 
            // HongKongLabel
            // 
            this.HongKongLabel.AutoSize = true;
            this.HongKongLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HongKongLabel.Location = new System.Drawing.Point(-1, 201);
            this.HongKongLabel.Name = "HongKongLabel";
            this.HongKongLabel.Size = new System.Drawing.Size(117, 25);
            this.HongKongLabel.TabIndex = 32;
            this.HongKongLabel.Text = "Hong Kong:";
            // 
            // LondonLabel
            // 
            this.LondonLabel.AutoSize = true;
            this.LondonLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LondonLabel.Location = new System.Drawing.Point(-1, 239);
            this.LondonLabel.Name = "LondonLabel";
            this.LondonLabel.Size = new System.Drawing.Size(84, 25);
            this.LondonLabel.TabIndex = 33;
            this.LondonLabel.Text = "London:";
            // 
            // RomeLabel
            // 
            this.RomeLabel.AutoSize = true;
            this.RomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RomeLabel.Location = new System.Drawing.Point(-1, 56);
            this.RomeLabel.Name = "RomeLabel";
            this.RomeLabel.Size = new System.Drawing.Size(69, 25);
            this.RomeLabel.TabIndex = 34;
            this.RomeLabel.Text = "Rome:";
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(222, 383);
            this.Controls.Add(this.RomeLabel);
            this.Controls.Add(this.LondonLabel);
            this.Controls.Add(this.HongKongLabel);
            this.Controls.Add(this.WashingtonDCLabel);
            this.Controls.Add(this.TokyoLabel);
            this.Controls.Add(this.NewYorkLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.HideButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form9";
            this.Text = "Clock";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form9_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button HideButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label NewYorkLabel;
        private System.Windows.Forms.Label TokyoLabel;
        private System.Windows.Forms.Label WashingtonDCLabel;
        private System.Windows.Forms.Label HongKongLabel;
        private System.Windows.Forms.Label LondonLabel;
        private System.Windows.Forms.Label RomeLabel;
    }
}