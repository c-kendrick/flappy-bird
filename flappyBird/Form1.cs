using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace flappyBird
{
    public partial class form1 : Form
    {
        int pipeSpeed = 8;
        int gravity = 13;
        int gravity2 = 5;
        int score = 0;
        int score2 = 0;
        int x = 1;
        int num1, num2, intHscore;
        bool isPlaying = false;
        Random rnd = new Random();
        SoundPlayer wing = new SoundPlayer(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\Resources\wing.wav");
        SoundPlayer hit = new SoundPlayer(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\Resources\hit.wav");
        SoundPlayer point = new SoundPlayer(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\Resources\point.wav");

        public form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.X)
            {
                Process.Start(@"C:\Users\Christopher\Documents\Programming\Untitled Coup Game\Test Thing\Test Thing\obj\Debug\Test Thing.exe");
                Application.Exit();
            }
            
            if (e.KeyCode == Keys.Space && endgametimer1.Enabled == false)
            {
                timer2.Enabled = true;
                timer3.Enabled = true;
                if (!isPlaying)
                {
                    wing.Play();
                }
            }

            if (e.KeyCode == Keys.Enter && endgametimer2.Enabled == false)
            {
                timer4.Enabled = true;
                timer5.Enabled = true;

                if (!isPlaying)
                {
                    wing.Play();
                }
            }

            if (e.KeyCode == Keys.R)
            {
                if (gameTimer.Enabled == false)
                {
                    endgametimer1.Enabled = false;
                    x = 1;
                    pipeSpeed = 8;
                    flappyBird.Visible = true;
                    pipeTop.Left = 550;
                    pipeTop.Top = -266;

                    pipeBottom.Left = 550;
                    pipeBottom.Top = 507;

                    flappyBird.Top = 319;
                    score = 0;
                    score2 = 0;
                    scoreText.Text = "Score: " + score.ToString();
                    scoreText2.Text = "2 Players: Hit P to Start.";
                    gameTimer.Start();
                    timer1.Start();
                    flappyBird2.Visible = false;
                }
            }

            if (e.KeyCode == Keys.P)
            {
                if (gameTimer2.Enabled == false && gameTimer.Enabled == false)
                {
                    endgametimer1.Enabled = false;
                    endgametimer2.Enabled = false;
                    x = 1;
                    pipeSpeed = 8;
                    flappyBird.Visible = true;
                    flappyBird2.Visible = true;

                    pipeTop.Left = 550;
                    pipeTop.Top = -266;

                    pipeBottom.Left = 550;
                    pipeBottom.Top = 507;

                    flappyBird.Top = 319;
                    flappyBird2.Top = 419;

                    score = 0;
                    score2 = 0;

                    scoreText.Text = "Score: " + score.ToString();
                    scoreText2.Text = "Score: " + score2.ToString();
                    gameTimer.Start();
                    gameTimer2.Start(); 
                    timer1.Start();
                }
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 13;
            }

            if (e.KeyCode == Keys.Enter)
            {
                gravity2 = 13;
            }
        }

        private void endGame() {
            hit.Play();
            if (gameTimer2.Enabled == false)
            {

                timer1.Stop();
            }



            endgametimer1.Start();
            gameTimer.Stop();

            string strHscore = System.IO.File.ReadAllText(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\bin\Debug\hscore.txt");
            Int32.TryParse(strHscore, out intHscore);
            if (score > intHscore)
            {
                var scoreInt = score;
                File.WriteAllText("hscore.txt", scoreInt.ToString());
            }


            strHscore = System.IO.File.ReadAllText(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\bin\Debug\hscore.txt");
            Int32.TryParse(strHscore, out intHscore);
            scoreText.Text = "Score: " + score.ToString() + " Game Over! High Score: " + intHscore;
        }

        private void endGame2()
        {
            hit.Play();
            if (gameTimer.Enabled == false)
            {
                timer1.Stop();
            }


            endgametimer2.Start();
            gameTimer2.Stop();

            string strHscore = System.IO.File.ReadAllText(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\bin\Debug\hscore.txt");
            Int32.TryParse(strHscore, out intHscore);
            if (score2 > intHscore)
            {
                var scoreInt = score2;
                File.WriteAllText("hscore.txt", scoreInt.ToString());
            }

            strHscore = System.IO.File.ReadAllText(@"C:\Users\Christopher\Documents\Programming\Flappy Bird Game\flappyBird\flappyBird\bin\Debug\hscore.txt");
            Int32.TryParse(strHscore, out intHscore);

            scoreText2.Text = "Score: " + score2.ToString() + " Game Over! High Score: " + intHscore;
        }

        private void pipeBottom_Click(object sender, EventArgs e)
        {

        }

        private void scoreText_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            flappyBird.Top += gravity;

            if (flappyBird.Bounds.IntersectsWith(pipeBottom.Bounds) || 
                flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBird.Bounds.IntersectsWith(ground.Bounds) ||
                flappyBird.Bounds.IntersectsWith(ceiling.Bounds)) {
                endGame();
            }
        }

        private void gameTimerEvent2(object sender, EventArgs e)
        {
            flappyBird2.Top += gravity2;

            if (flappyBird2.Bounds.IntersectsWith(pipeBottom.Bounds) ||
                flappyBird2.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBird2.Bounds.IntersectsWith(ground.Bounds) ||
                flappyBird2.Bounds.IntersectsWith(ceiling.Bounds))
            {
                endGame2();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            flappyBird.Top = flappyBird.Top - 20;
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            timer2.Enabled = false;
            timer3.Enabled = false;
        }

        private void endgametimer1_Tick(object sender, EventArgs e)
        {
            flappyBird.Top += 30;
        }

        private void endgametimer2_Tick(object sender, EventArgs e)
        {
            flappyBird2.Top += 30;
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            flappyBird2.Top = flappyBird2.Top - 20;
        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            timer4.Enabled = false;
            timer5.Enabled = false;
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            isPlaying = false;
            soundTimer.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;

            if (pipeTop.Left < -100)
            {
                pipeTop.Left = 550;
                num1 = rnd.Next(-500, -50);
                pipeTop.Top = num1;
            }

            if (pipeBottom.Left < -100)
            {
                pipeBottom.Left = 550;

                num2 = rnd.Next(750, 800);
                num2 = num1 + num2;

                pipeBottom.Top = num2;
                if (gameTimer.Enabled == true)
                {
                    score++;
                }

                if (gameTimer2.Enabled == true)
                {
                    score2++;
                }
                
                if (gameTimer.Enabled == true)
                {
                    scoreText.Text = "Score: " + score.ToString();
                }

                if (gameTimer2.Enabled == true)
                {
                    scoreText2.Text = "Score: " + score2.ToString();
                }
                point.Play();
                isPlaying = true;
                soundTimer.Start();

                if (score > x || score2 > x)
                {
                    pipeSpeed = pipeSpeed + 1;
                    x = x + 4;
                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
