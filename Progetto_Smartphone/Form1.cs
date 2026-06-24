/*
 * This project simulates a smartphone with various applications using a parent class called "App"
 * and multiple inherited classes named after the respective apps.
 * It also utilizes functions to prevent the closure of the forms ensuring the data remain in memory.
 * DateTime and Timer are also used for continuous functionality.
 * Using of WMPLib for the "Music" app.
 * Using of System.IO for the "Music" app.
*/

///
/// Credits
///

//Main Developer: Stefano Catalin D'Alessandro.
//Primary Designers: Stefano Catalin D'Alessandro, Luca Montersino.
//Primary Idea Contributors: Luca Montersino, Gabriel Cadeddu.
//Main Comment Writer: Luca Montersino.
//Main Comment Translator: Gabriel Cadeddu.
//Primary Testers: Stefano Catalin D'Alessandro, Luca Montersino, Gabriel Cadeddu.
//External Testers: Acquaintances of the project members.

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
    public partial class Form1 : Form
    {
        private ToolTip TP1 = new ToolTip(); //Initializes a tooltip object used for showing informational text on UI elements

        // Declare instances of various application classes
        private CalculatorApp Calculator = new CalculatorApp();
        private ChatApp Chat = new ChatApp();
        private CalendarApp Calendar = new CalendarApp();
        private PhonebookApp Phonebook = new PhonebookApp();
        private MusicApp Music = new MusicApp();
        private SettingsApp Setting;
        private NoteApp Note = new NoteApp();
        private ClockApp Clock = new ClockApp();

        // Declare Timer objects to manage periodic tasks
        private Timer ClockTimer = new Timer();
        private Timer BatteryTimer = new Timer();
        private Timer RechargeTimer = new Timer();

        int BatteryLevel = 100; // Sets initial battery level to 100%
        
        public Form1()
        {
            InitializeComponent();
            InitializeTimer(); //Calls method to initialize and start timers
            Setting = new SettingsApp(this); //Initializes the SettingsApp instance
                                             //passing the current form as a parameter to make it work properly
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ///
            /// Sets tooltip properties for a UI element (OnOffButton)
            ///
            TP1.AutoPopDelay = 5000;
            TP1.InitialDelay = 100;
            TP1.ReshowDelay = 500;
            TP1.SetToolTip(this.OnOffButton, "Power button"); //Tooltip for On/Off button

            TimeLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm"); //Sets current date and time format for the label
            BatteryLabel.Text = "100"; //Displays initial battery level on the UI
            
        }

        private void InitializeTimer()
        {
            ///
            /// Configures the ClockTimer to update every second
            ///
            ClockTimer.Interval = 1000; //Set interval to 1 second (1000 milliseconds)
            ClockTimer.Tick += Clock_Timer_Tick; //Event handler for the "Tick" event, subscribe to the "Tick" event to update the time
            ClockTimer.Start(); //Starts the ClockTimer to begin periodic execution at the set interval

            ///
            /// Configures the BatteryTimer to update every minute
            ///
            BatteryTimer.Interval = 60000; //Set interval to 1 minute (60000 milliseconds)
            BatteryTimer.Tick += Battery_Timer_Tick; //Event handler for the "Tick" event, subscribe to the Tick event to update the battery label
            BatteryTimer.Start(); //Starts the BatteryTimer to begin periodic execution.    
         }


        //Updates the TimeLabel with the current time at every tick
        private void Clock_Timer_Tick(object sender, EventArgs e)
        {
            TimeLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"); //Update the label with current date and time
        }

        ///
        /// Battery section
        ///
        
        //Handles battery level reduction and displays appropriate warnings
        private void Battery_Timer_Tick(object sender, EventArgs e)
        {
            BatteryLevel--; //Decreases battery level by 1
            BatteryLabel.Text = BatteryLevel.ToString(); //Updates battery label with the new level.

            ///
            /// Displays a message when battery reaches critical levels
            ///
            if (BatteryLevel == 20)
            {
                MessageBox.Show("Low Battery, 20%.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else if (BatteryLevel == 10)
            {
                MessageBox.Show("Low Battery, 10%. Please Recharge!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (BatteryLevel == 1)
            {
                MessageBox.Show("Battery At 1%! The Phone Will Shut Down!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else if (BatteryLevel == 0)
            {
                
                BatteryTimer.Stop();//Stops the battery timer and handles UI updates when the battery is drained
                ScreenOffPic.Visible = true; //Displays an image to indicate the screen is off
                MessageBox.Show("Battery Drained!", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                StartRechargeButton.Visible = true; //Shows recharge button
                StartRechargeButton.Enabled = true; //Enables the recharge button
                StopRechargeButton.Visible = false; //Hides stop recharge button
                StopRechargeButton.Enabled = false; //Disables stop recharge button
                OnOffButton.Enabled = false; //Disables On/Off button
                TP1.SetToolTip(this.OnOffButton, "Power button unavailable, charge the device to at least 20%.");
            }
        }

        //Handles battery recharge process and updates UI elements accordingly.
        private void Recharge_Battery_Timer_Tick(object sender, EventArgs e)
        {
            BatteryTimer.Stop(); //Stops the BatteryTimer to prevent further discharges during recharge

            //Updates UI when battery is recharged to 20% or more
            if (BatteryLevel >= 20)
            {
                StopRechargeButton.Enabled = true; //Enables the stop recharge button
                StopRechargeButton.Visible = true; //Makes the stop recharge button visible
                OnOffButton.Enabled = true; //Enables the On/Off button
                TP1.SetToolTip(this.OnOffButton, "Power button");
            }

            // Completes recharge process when battery is full.
            if (BatteryLevel >= 100)
            {
                StopRecharge(); //Stops the recharge process when the battery is full
                BatteryTimer.Start(); //Restarts the battery timer
                StopRechargeButton.Visible = false; //Hides stop recharge button
                StopRechargeButton.Enabled = false; //Disables stop recharge button
                MessageBox.Show("The phone has completed charging.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnOffButton.Enabled = true; //Enables the On/Off button after charging is complete
                return;
            }

            BatteryLevel++; //Increases battery level by 1%
            BatteryLabel.Text = BatteryLevel.ToString(); // Updates battery label with the new level
        }

        //Starts the battery recharge process by initializing the recharge timer
        private void StartRecharge()
        {
            RechargeTimer.Stop(); //Stops the current recharge timer before reinitializing
            RechargeTimer.Tick -= Recharge_Battery_Timer_Tick; //Removes any existing event handlers
            RechargeTimer.Tick += Recharge_Battery_Timer_Tick; //Adds the recharge event handler
            RechargeTimer.Interval = 83; //Sets timer interval to simulate charging
            RechargeTimer.Start(); //Starts the recharge timer
        }

        //Stops the battery recharge process and restores the previous battery timer
        private void StopRecharge()
        {
            RechargeTimer.Stop(); //Stops the recharge timer
            RechargeTimer.Tick -= Recharge_Battery_Timer_Tick; //Removes the recharge event handler to ensure that there is only one
            StopRechargeButton.Visible = false; //Hides stop recharge button
            StopRechargeButton.Enabled = false; //Disables stop recharge button
            BatteryTimer.Start(); //Starts the battery timer to resume normal operation
        }

        ///
        /// Event handlers for different app buttons that trigger the corresponding apps.
        ///
        
        private void CalculatorButton_Click(object sender, EventArgs e) { Calculator.Run(); }
        private void ChatButton_Click(object sender, EventArgs e) { Chat.Run(); }
        private void CalendarButton_Click(object sender, EventArgs e) { Calendar.Run(); }
        private void PhonebookButton_Click(object sender, EventArgs e) { Phonebook.Run(); }
        private void SettingsButton_Click(object sender, EventArgs e) { Setting.Run(); }
        private void MailButton_Click(object sender, EventArgs e) { System.Diagnostics.Process.Start("https://mail.google.com"); }
        private void NoteButton_Click(object sender, EventArgs e) { Note.Run(); }
        private void MusicButton_Click(object sender, EventArgs e) { Music.Run(); }
        private void ClockButton_Click(object sender, EventArgs e) { Clock.Run(); }

        ///
        /// Controls volume increase and decrease via the VolumeBar control
        ///
        private void VolumeUpButton_Click(object sender, EventArgs e)
        {
            if (VolumeBar.Value == 100) return; // revents volume from exceeding 100
            VolumeBar.Value += 10; //Increases volume by 10%
        }

        private void VolumeDownButton_Click(object sender, EventArgs e)
        {
            if (VolumeBar.Value == 0) return; //Prevents volume from going below 0
            VolumeBar.Value -= 10; //Decreases volume by 10%
        }

        //Toggles the screen on/off and adjusts battery timer intervals accordingly
        private void OnOffButton_Click(object sender, EventArgs e)
        {
            if (ScreenOffPic.Visible == true)
            {
                ScreenOffPic.Visible = false; //Turns the screen on
            }
            else
            {
                ScreenOffPic.Visible = true; //Turns the screen off
            }

            //Adjusts the battery timer interval based on screen state.
            if (ScreenOffPic.Visible == true)
            {
                BatteryTimer.Interval = 90000; //Slower battery drain when the screen is off
            }
            else
            {
                BatteryTimer.Interval = 60000; //Normal battery drain rate
            }
        }

        // Starts the recharge process when the recharge button is clicked.
        private void RechargeButton_Click(object sender, EventArgs e) { StartRecharge(); }

        // Stops the recharge process when the stop recharge button is clicked.
        private void StopRechargeButton_Click(object sender, EventArgs e) { StopRecharge(); }    
    }
}

///
/// Other Credits
///

//Main Easteregg Helper: Mattia Andrea Marchegiani