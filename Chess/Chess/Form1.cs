using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chess // This application uses the Control.Draggable package from nuget.org.
{
    public partial class Form1 : Form
    {
        //Create and iniitalize an object of the ChessClock class, so that we can use the chess clock feature
        ChessClock clock = new ChessClock();
        
        private bool isDragging = false;
        private Point dragStartPoint;
        private PictureBox draggedPictureBox;
        
        public Form1()
        {
            InitializeComponent();
        }

        class ChessClock 
        {
            // The minutes and the seconds remaining for Player 1 and Player 2 respectively will be stored in these variables
            public sbyte player1_minutes, player1_seconds, player2_minutes, player2_seconds;

            //Display a message saying that Player 1 (White) has lost due to running out of time
            public void player1_time_lose()
            {
                MessageBox.Show("White's time is up","White has lost");
            }

            // Display a message saying that Player 2 (Black) has lost due to running out of time
            public void player2_time_lose()
            {
                MessageBox.Show("Black's time is up", "Black has lost");
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
                        
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                draggedPictureBox = sender as PictureBox;
                dragStartPoint = e.Location;
                if (draggedPictureBox != null)
                {
                    draggedPictureBox.BringToFront();
                }
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && draggedPictureBox != null)
            {
                Point newLocation = draggedPictureBox.Location;
                newLocation.X += e.X - dragStartPoint.X;
                newLocation.Y += e.Y - dragStartPoint.Y;
                draggedPictureBox.Location = newLocation;
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                draggedPictureBox = null;
            }
        }

        // Click this button to end Player 1's turn
        private void button2_Click(object sender, EventArgs e) 
        {
            // Pause Player 1's time, since their turn has ended
            timer1.Enabled = false;

            //Resume Player 2's time, since their turn has started
            timer2.Enabled = true;

            // Disable Player 1's "end move" button, so that it can't be clicked when it's the other player's turn
            button2.Enabled = false;

            // Enable Player 2's "end move" button, so they can click it to end their move when they're done with it
            button1.Enabled = true;
        }

        // Click this button to end Player 2's turn
        private void button1_Click(object sender, EventArgs e)
        {
            // Pause Player 2's time, since their turn has ended
            timer2.Enabled = false;

            //Resume Player 1's time, since their turn has started
            timer1.Enabled = true;

            // Disable Player 2's "end move" button, so that it can't be clicked when it's the other player's turn
            button1.Enabled = false;

            // Enable Player 1's "end move" button, so they can click it to end their move when they're done with it
            button2.Enabled = true;
        }

        // Click this button to start the game
        private void button3_Click(object sender, EventArgs e)
        {
            // Check if both players have entered their names in the respective textboxes, so the game can start
            // Essentially the program checks if neither name textbox contains blank characters or no characters at all
            // At least one non-blank character must be inserted in each textbox so the game can start
            if (!String.IsNullOrWhiteSpace(textBox1.Text) && !String.IsNullOrWhiteSpace(textBox2.Text))
            {
                // Player 1 (White)'s  time starts running
                timer1.Enabled = true; 

                // Both name fields are made non-editable so players can't edit them in mid-game
                textBox1.Enabled = false;
                textBox2.Enabled = false;

                // Disable the "Start Game" button once the game has started, so that it can't be disrupted
                button3.Enabled = false;

                // Enable Player 1's "end move" button, so they can click it to end their move when they're done with it
                button2.Enabled = true;

                // Set the available time of both players to 15 minutes
                clock.player1_minutes = 15;
                clock.player1_seconds = 0;
                clock.player2_minutes = 15;
                clock.player2_seconds = 0;

                pictureBox2.MouseDown += PictureBox_MouseDown;
                pictureBox2.MouseMove += PictureBox_MouseMove;
                pictureBox2.MouseUp += PictureBox_MouseUp;
                pictureBox3.MouseDown += PictureBox_MouseDown;
                pictureBox3.MouseMove += PictureBox_MouseMove;
                pictureBox3.MouseUp += PictureBox_MouseUp;
                pictureBox4.MouseDown += PictureBox_MouseDown;
                pictureBox4.MouseMove += PictureBox_MouseMove;
                pictureBox4.MouseUp += PictureBox_MouseUp;
                pictureBox5.MouseDown += PictureBox_MouseDown;
                pictureBox5.MouseMove += PictureBox_MouseMove;
                pictureBox5.MouseUp += PictureBox_MouseUp;
                pictureBox6.MouseDown += PictureBox_MouseDown;
                pictureBox6.MouseMove += PictureBox_MouseMove;
                pictureBox6.MouseUp += PictureBox_MouseUp;
                pictureBox7.MouseDown += PictureBox_MouseDown;
                pictureBox7.MouseMove += PictureBox_MouseMove;
                pictureBox7.MouseUp += PictureBox_MouseUp;
                pictureBox8.MouseDown += PictureBox_MouseDown;
                pictureBox8.MouseMove += PictureBox_MouseMove;
                pictureBox8.MouseUp += PictureBox_MouseUp;
                pictureBox9.MouseDown += PictureBox_MouseDown;
                pictureBox9.MouseMove += PictureBox_MouseMove;
                pictureBox9.MouseUp += PictureBox_MouseUp;
                pictureBox10.MouseDown += PictureBox_MouseDown;
                pictureBox10.MouseMove += PictureBox_MouseMove;
                pictureBox10.MouseUp += PictureBox_MouseUp;
                pictureBox11.MouseDown += PictureBox_MouseDown;
                pictureBox11.MouseMove += PictureBox_MouseMove;
                pictureBox11.MouseUp += PictureBox_MouseUp;
                pictureBox12.MouseDown += PictureBox_MouseDown;
                pictureBox12.MouseMove += PictureBox_MouseMove;
                pictureBox12.MouseUp += PictureBox_MouseUp;
                pictureBox13.MouseDown += PictureBox_MouseDown;
                pictureBox13.MouseMove += PictureBox_MouseMove;
                pictureBox13.MouseUp += PictureBox_MouseUp;
                pictureBox14.MouseDown += PictureBox_MouseDown;
                pictureBox14.MouseMove += PictureBox_MouseMove;
                pictureBox14.MouseUp += PictureBox_MouseUp;
                pictureBox15.MouseDown += PictureBox_MouseDown;
                pictureBox15.MouseMove += PictureBox_MouseMove;
                pictureBox15.MouseUp += PictureBox_MouseUp;
                pictureBox16.MouseDown += PictureBox_MouseDown;
                pictureBox16.MouseMove += PictureBox_MouseMove;
                pictureBox16.MouseUp += PictureBox_MouseUp;
                pictureBox17.MouseDown += PictureBox_MouseDown;
                pictureBox17.MouseMove += PictureBox_MouseMove;
                pictureBox17.MouseUp += PictureBox_MouseUp;
                pictureBox18.MouseDown += PictureBox_MouseDown;
                pictureBox18.MouseMove += PictureBox_MouseMove;
                pictureBox18.MouseUp += PictureBox_MouseUp;
                pictureBox19.MouseDown += PictureBox_MouseDown;
                pictureBox19.MouseMove += PictureBox_MouseMove;
                pictureBox19.MouseUp += PictureBox_MouseUp;
                pictureBox20.MouseDown += PictureBox_MouseDown;
                pictureBox20.MouseMove += PictureBox_MouseMove;
                pictureBox20.MouseUp += PictureBox_MouseUp;
                pictureBox21.MouseDown += PictureBox_MouseDown;
                pictureBox21.MouseMove += PictureBox_MouseMove;
                pictureBox21.MouseUp += PictureBox_MouseUp;
                pictureBox22.MouseDown += PictureBox_MouseDown;
                pictureBox22.MouseMove += PictureBox_MouseMove;
                pictureBox22.MouseUp += PictureBox_MouseUp;
                pictureBox23.MouseDown += PictureBox_MouseDown;
                pictureBox23.MouseMove += PictureBox_MouseMove;
                pictureBox23.MouseUp += PictureBox_MouseUp;
                pictureBox24.MouseDown += PictureBox_MouseDown;
                pictureBox24.MouseMove += PictureBox_MouseMove;
                pictureBox24.MouseUp += PictureBox_MouseUp;
                pictureBox25.MouseDown += PictureBox_MouseDown;
                pictureBox25.MouseMove += PictureBox_MouseMove;
                pictureBox25.MouseUp += PictureBox_MouseUp;
                pictureBox26.MouseDown += PictureBox_MouseDown;
                pictureBox26.MouseMove += PictureBox_MouseMove;
                pictureBox26.MouseUp += PictureBox_MouseUp;
                pictureBox27.MouseDown += PictureBox_MouseDown;
                pictureBox27.MouseMove += PictureBox_MouseMove;
                pictureBox27.MouseUp += PictureBox_MouseUp;
                pictureBox28.MouseDown += PictureBox_MouseDown;
                pictureBox28.MouseMove += PictureBox_MouseMove;
                pictureBox28.MouseUp += PictureBox_MouseUp;
                pictureBox29.MouseDown += PictureBox_MouseDown;
                pictureBox29.MouseMove += PictureBox_MouseMove;
                pictureBox29.MouseUp += PictureBox_MouseUp;
                pictureBox30.MouseDown += PictureBox_MouseDown;
                pictureBox30.MouseMove += PictureBox_MouseMove;
                pictureBox30.MouseUp += PictureBox_MouseUp;
                pictureBox31.MouseDown += PictureBox_MouseDown;
                pictureBox31.MouseMove += PictureBox_MouseMove;
                pictureBox31.MouseUp += PictureBox_MouseUp;
                pictureBox32.MouseDown += PictureBox_MouseDown;
                pictureBox32.MouseMove += PictureBox_MouseMove;
                pictureBox32.MouseUp += PictureBox_MouseUp;
                pictureBox33.MouseDown += PictureBox_MouseDown;
                pictureBox33.MouseMove += PictureBox_MouseMove;
                pictureBox33.MouseUp += PictureBox_MouseUp;
            }
            else // If at least 1 player hasn't entered their name, display a message saying that the game can't start because of it
            {
                MessageBox.Show("At least one player hasn't enter their name.","The game can't start");
            }
        }

        // Player 1's clock. 1 tick = 1000 ms = 1 second
        private void timer1_Tick(object sender, EventArgs e)
        {
            // Reduce the seconds in Player 1's clock by 1
            clock.player1_seconds--;

            // When the seconds reach zero, reduce the minutes by one, and reset the seconds to 59
            // The clock can display zero seconds, but no less than that
            if (clock.player1_seconds == -1)
            {
                clock.player1_minutes--;
                clock.player1_seconds = 59;

                // Update the time in the GUI appropriately
                label4.Text = "Time: " + clock.player1_minutes + ":" + "00";
            }
            // Display the seconds correctly, even if the seconds left in the current minute are less than 10
            if (clock.player1_seconds < 10) 
            {
                label4.Text = "Time: " + clock.player1_minutes + ":0" + clock.player1_seconds;
            }
            else 
            {
                label4.Text = "Time: " + clock.player1_minutes + ":" + clock.player1_seconds;
            }
            // When the time is up, pause both timers and display the message saying that White has lost
            if (clock.player1_seconds == -1 && clock.player1_minutes == 0)
            {
                timer1.Enabled = false;
                timer2.Enabled = false;
                clock.player1_time_lose();
            }
        }

        private void timer2_Tick(object sender, EventArgs e) // Same for Player 2's clock
        {
            clock.player2_seconds--;
            if (clock.player2_seconds == -1)
            {
                clock.player2_minutes--;
                clock.player2_seconds = 59;
                label1.Text = "Time: " + clock.player2_minutes + ":" + "00";
            }
            if (clock.player2_seconds < 10)
            {
                label1.Text = "Time: " + clock.player2_minutes + ":" + "0" + clock.player2_seconds;
            }
            else
            {
                label1.Text = "Time: " + clock.player2_minutes + ":" + clock.player2_seconds;
            }
            if (clock.player2_seconds == -1 && clock.player2_minutes == 0)
            {
                timer1.Enabled = false;
                timer2.Enabled = false;
                clock.player2_time_lose();
            }
        }
    }
}
