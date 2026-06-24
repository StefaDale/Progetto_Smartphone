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
    public partial class Form7 : Form
    {
        private Form1 F1; //Reference to the parent form (Form1)

        public Form7(Form1 form1)
        {
            InitializeComponent();
            F1 = form1; //Store the reference to Form1
        }

        private void BlueRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (BlueRadioButton.Checked == true) //Check if Blue is selected
            {
                F1.BackColor = Color.RoyalBlue; //Change the background color of Form1 to Royal Blue
            }
            else if (RedRadioButton.Checked == true) //Check if Red is selected
            {
                F1.BackColor = Color.Red; //Change the background color of Form1 to Red
            }
            else
            {
                F1.BackColor = Color.Lime; //Change the background color of Form1 to Lime
            }
        }

        private void RedRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (BlueRadioButton.Checked == true)
            {
                F1.BackColor = Color.RoyalBlue;
            }
            else if (RedRadioButton.Checked == true)
            {
                F1.BackColor = Color.Red;
            }
            else
            {
                F1.BackColor = Color.Lime;
            }
        }

        private void GreenRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (BlueRadioButton.Checked == true)
            {
                F1.BackColor = Color.RoyalBlue;
            }
            else if (RedRadioButton.Checked == true)
            {
                F1.BackColor = Color.Red;
            }
            else
            {
                F1.BackColor = Color.Lime;
            }
        }

        private void NotificationsButton_Click(object sender, EventArgs e)
        {
            //Toggle the notification status between "On" and "Off"
            switch (NotificationsLabel.Text)
            {
                case "On":
                    NotificationsLabel.Text = "Off";
                    break;
                case "Off":
                    NotificationsLabel.Text = "On";
                    break;
                default:
                    NotificationsLabel.Text = "On"; //Default to "On"
                    break;
            }
        }

        private void MobileDataButton_Click(object sender, EventArgs e)
        {
            //Toggle mobile data status between "On" and "Off"
            switch (MobileDataLabel.Text)
            {
                case "On":
                    MobileDataLabel.Text = "Off";
                    F1.MobileDataPictureBox.Visible = false; //Hide the mobile data icon
                    break;
                case "Off":
                    MobileDataLabel.Text = "On";
                    F1.MobileDataPictureBox.Visible = true; //Show the mobile data icon
                    break;
                default:
                    MobileDataLabel.Text = "On"; //Default to "On"
                    F1.MobileDataPictureBox.Visible = true; //Show the mobile data icon
                    break;
            }
        }

        private void WirelessConnectionButton_Click(object sender, EventArgs e)
        {
            //Toggle wireless connection status between "On" and "Off"
            switch (WirelessConnectionLabel.Text)
            {
                case "On":
                    WirelessConnectionLabel.Text = "Off";
                    F1.WirelessPictureBox.Visible = false; //Hide the wireless connection icon
                    break;
                case "Off":
                    WirelessConnectionLabel.Text = "On";
                    F1.WirelessPictureBox.Visible = true; //Show the wireless connection icon
                    break;
                default:
                    WirelessConnectionLabel.Text = "On"; //Default to "On"
                    F1.WirelessPictureBox.Visible = true; //Show the wireless connection icon
                    break;
            }
        }

        private void DeviceInfos_Click(object sender, EventArgs e)
        {
            //Display a message box with device information
            MessageBox.Show("Device Name: Phone.\n" +
                            "OS Version: 1.0\n" +
                            "CPU: Snapdragon 8 Elitè\n" +
                            "RAM: 8 GB\n" +
                            "Display: AMOLED 2X 720 x 1600\n" +
                            "Camera: Anterior 20 MP, Rear: 50 MP\n" +
                            "Battery Capacity: 6000 mAh\n" +
                            "Serial Number: KL3C912O8R\n" +
                            "Capacity: 256 GB.\n" +
                            "Warranty: 2 Years.", "Device Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form7_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }
    }
}
