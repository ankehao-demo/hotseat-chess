using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chess
{
    public partial class Form1 : Form
    {
        //Create and iniitalize an object of the ChessClock class, so that we can use the chess clock feature
        ChessClock clock = new ChessClock();
        
        private bool isDragging = false;
        private Point dragStartPoint;
        private PictureBox draggedPictureBox = null;
        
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

                MakePieceDraggable(pictureBox2);
                MakePieceDraggable(pictureBox3);
                MakePieceDraggable(pictureBox4);
                MakePieceDraggable(pictureBox5);
                MakePieceDraggable(pictureBox6);
                MakePieceDraggable(pictureBox7);
                MakePieceDraggable(pictureBox8);
                MakePieceDraggable(pictureBox9);
                MakePieceDraggable(pictureBox10);
                MakePieceDraggable(pictureBox11);
                MakePieceDraggable(pictureBox12);
                MakePieceDraggable(pictureBox13);
                MakePieceDraggable(pictureBox14);
                MakePieceDraggable(pictureBox15);
                MakePieceDraggable(pictureBox16);
                MakePieceDraggable(pictureBox17);
                MakePieceDraggable(pictureBox18);
                MakePieceDraggable(pictureBox19);
                MakePieceDraggable(pictureBox20);
                MakePieceDraggable(pictureBox21);
                MakePieceDraggable(pictureBox22);
                MakePieceDraggable(pictureBox23);
                MakePieceDraggable(pictureBox24);
                MakePieceDraggable(pictureBox25);
                MakePieceDraggable(pictureBox26);
                MakePieceDraggable(pictureBox27);
                MakePieceDraggable(pictureBox28);
                MakePieceDraggable(pictureBox29);
                MakePieceDraggable(pictureBox30);
                MakePieceDraggable(pictureBox31);
                MakePieceDraggable(pictureBox32);
                MakePieceDraggable(pictureBox33);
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

        private void MakePieceDraggable(PictureBox pictureBox)
        {
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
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
    }
}
