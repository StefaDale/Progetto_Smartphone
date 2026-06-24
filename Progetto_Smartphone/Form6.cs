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
    public partial class Form6 : Form
    {
        // Instantiates a Windows Media Player object to handle audio playback
        WindowsMediaPlayer MusicPlayer = new WindowsMediaPlayer();

        // Boolean variable to manage shuffle state
        bool Shuffle = false;

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            LoadPlaylist(); // Loads the playlist when the form is initialized
            MusicPlayer.PlayStateChange += new _WMPOCXEvents_PlayStateChangeEventHandler(MusicPlayer_PlayStateChange); //Event handler for monitoring the playback state changes
        }


        //Method to load the playlist
        private void LoadPlaylist()
        {
            // Creates a new playlist object within the Windows Media Player library
            IWMPPlaylist Playlist = MusicPlayer.playlistCollection.newPlaylist("Playlist");

            // Defines the path to the "Music" folder within the application directory
            string MusicFolder = Path.Combine(Application.StartupPath, "Music");

            // Checks if the "Music" directory exists
            if (!Directory.Exists(MusicFolder))
            {
                MessageBox.Show(string.Format("Folder {0} does not found!", "Music"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Retrieves all .mp3 files from the "Music" directory
            string[] mp3Files = Directory.GetFiles(MusicFolder, "*.mp3");

            // If no .mp3 files are found, display a warning and exit
            if (mp3Files.Length == 0)
            {
                MessageBox.Show(string.Format("No .mp3 files found in the {0} folder.", "Music"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If shuffle mode is enabled, randomize the playlist order
            if (Shuffle)
            {
                mp3Files = ShufflePlaylist(mp3Files);
            }

            // Adds each .mp3 file to the playlist
            foreach (string File in mp3Files)
            {
                Playlist.appendItem(MusicPlayer.newMedia(File));
            }

            // Sets the created playlist as the current playlist in the player
            MusicPlayer.currentPlaylist = Playlist;
            MusicPlayer.controls.pause(); // Ensures playback is paused when the form loads
        }


        //Check if the state of the player change
        private void MusicPlayer_PlayStateChange(int NewState)
        {
            //Check if there is a media file currently playing
            if (MusicPlayer.currentMedia != null)
            {
                //Update the label with the name of the currently playing file
                MusicLabel.Text = MusicPlayer.currentMedia.name;
            }

        }

        private void PauseStartButton_Click(object sender, EventArgs e)
        {
            // Toggles between play and pause states based on the current playback status
            if (MusicPlayer.playState == WMPPlayState.wmppsPlaying)
            {
                MusicPlayer.controls.pause();
                PlayerStatusLabel.Text = "Play";
            }
            else
            {
                MusicPlayer.controls.play();
                PlayerStatusLabel.Text = "Pause";
            }
        }

        private void NextPlayButton_Click(object sender, EventArgs e)
        {
            // Skips to the next track in the playlist
            MusicPlayer.controls.next();
        }

        private void PreviousPlayButton_Click(object sender, EventArgs e)
        {
            // Moves to the previous track in the playlist
            MusicPlayer.controls.previous();
        }

        private void TenSecUpButton_Click(object sender, EventArgs e)
        {
            // Advances the track playback by 10 seconds
            MusicPlayer.controls.currentPosition += 10;
        }

        private void TenSecDownButton_Click(object sender, EventArgs e)
        {
            // Rewinds the track playback by 10 seconds
            MusicPlayer.controls.currentPosition -= 10;
        }

        private void ShuffleButton_Click(object sender, EventArgs e)
        {
            // Toggles shuffle mode on or off
            Shuffle = !Shuffle;
            LoadPlaylist(); // Reloads the playlist with the new order (shuffled or sequential)

            // Displays a message box indicating the shuffle status
            string status = Shuffle ? "Activated" : "Deactivated"; // "Shuffle ? 'Activated' : 'Deactivated'" is a ternary
                                                                   //operator that returns "Activated" if Shuffle is true,
                                                                   //otherwise "Deactivated". Like a if-else
            MessageBox.Show("Shuffle " + status, "Shuffle", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Method for Shuffle the playlist
        private string[] ShufflePlaylist(string[] Files)
        {
            // Uses LINQ (Language Integrated Query) to randomly reorder the playlist using a random number generator
            Random Random = new Random();
            return Files.OrderBy(x => Random.Next()).ToArray(); //x => Random.Next() is a lambda expression that generates
                                                                //a random number for each element in the array to
                                                                //randomize the order

            /*
                What is LINQ?
                LINQ (Language Integrated Query) is a C# feature that allows you to query data collections directly in code,
                similar to SQL, but integrated into the language. It enables concise and readable queries for
                manipulating and querying data (like arrays, lists, databases, etc.).
            */

        }

        private void AddMusicButton_Click(object sender, EventArgs e)
        {
            //Open a file selection dialog for the user to choose an MP3 file
            //"using" is used for:
            //                  Ensures that the OpenFileDialog instance is automatically disposed after use.
            //                  Prevents memory leaks by releasing system resources.
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "MP3 files (*.mp3)|*.mp3"; //Restrict file selection to MP3 format only
                openFileDialog.Multiselect = false; //Allow only a single file selection
                openFileDialog.Title = "Select an MP3 file to add";

                //Check if the user has selected a file
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string SelectedFile = openFileDialog.FileName; //Get the full path of the selected file
                    string MusicFolder = Path.Combine(Application.StartupPath, "Music"); //Define the target directory

                    //Ensure the Music folder exists, create it if necessary
                    if (!Directory.Exists(MusicFolder))
                    {
                        Directory.CreateDirectory(MusicFolder);
                    }

                    //Define the destination path inside the "Music" folder
                    string destinationPath = Path.Combine(MusicFolder, Path.GetFileName(SelectedFile));

                    try
                    {
                        //Check if the file already exists in the "Music" folder
                        if (File.Exists(destinationPath))
                        {
                            MessageBox.Show("The file already exists in the Music folder!", "Duplicate File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        //Copy the selected file to the "Music" folder
                        File.Copy(SelectedFile, destinationPath);

                        MessageBox.Show("MP3 file added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        //Refresh the playlist to include the newly added file
                        LoadPlaylist();
                    }
                    catch (Exception ex)
                    {
                        //Handle any potential errors during file copy operation
                        MessageBox.Show("Error adding the file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void HideButton_Click(object sender, EventArgs e)
        {
            this.Hide(); //Hides the form from view
        }

        private void Form6_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true; //Cancels the close event
            this.Hide(); //Hides the form instead
        }
    }
}