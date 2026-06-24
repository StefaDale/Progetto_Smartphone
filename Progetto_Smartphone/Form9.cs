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
    public partial class Form9 : Form
    {
        
        private Timer ClockTimer = new Timer(); //Timer object to update the clock every second

        public Form9()
        {
            InitializeComponent();
            ClockTimer.Interval = 1000; //Set the interval to 1 second (1000 milliseconds)
            ClockTimer.Tick += UpdateClock; //Event handler for the "Tick" event, subscribe to the Tick event to update the time
            ClockTimer.Start(); ///Starts the timer to begin periodic execution at the set interval
        }

        //Event that is called whenever is called, update the time displayed for each city
        private void UpdateClock(object sender, EventArgs e)
        {
            // Update the displayed time for each city
            RomeLabel.Text = "Rome: " + GetTimeForCity("Rome").ToString("HH:mm:ss");
            NewYorkLabel.Text = "New York: " + GetTimeForCity("New York").ToString("HH:mm:ss");
            TokyoLabel.Text = "Tokyo: " + GetTimeForCity("Tokyo").ToString("HH:mm:ss");
            WashingtonDCLabel.Text = "Washington DC: " + GetTimeForCity("Washington DC").ToString("HH:mm:ss");
            HongKongLabel.Text = "Hong Kong: " + GetTimeForCity("Hong Kong").ToString("HH:mm:ss");
            LondonLabel.Text = "London: " + GetTimeForCity("London").ToString("HH:mm:ss");
        }

        //Method to get the time for a specific city based on its timezone
        private DateTime GetTimeForCity(string city)
        {
            DateTime currentTime = DateTime.UtcNow; //Get the current time in UTC (Coordinated Universal Time)

            //Convert the UTC time to the specific city's local time
            switch (city)
            {
                case "Rome":
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(currentTime, "W. Europe Standard Time"); //Rome's timezone
                case "New York":
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(currentTime, "Eastern Standard Time"); //New York's timezone
                case "Tokyo":
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(currentTime, "Tokyo Standard Time"); //Tokyo's timezone
                case "Washington DC":
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(currentTime, "Eastern Standard Time"); //Washington DC's timezone
                case "Hong Kong":
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(currentTime, "China Standard Time"); //Hong Kong's timezone
                case "London":
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(currentTime, "GMT Standard Time"); //London's timezone
                default:
                    return currentTime; //Return UTC time if the city is not found
            }
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form9_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }
    }
}
