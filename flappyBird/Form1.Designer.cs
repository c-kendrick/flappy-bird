namespace flappyBird
{
    partial class form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form1));
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.scoreText = new System.Windows.Forms.Label();
            this.gameTimer2 = new System.Windows.Forms.Timer(this.components);
            this.scoreText2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.flappyBird2 = new System.Windows.Forms.PictureBox();
            this.ground = new System.Windows.Forms.PictureBox();
            this.pipeTop = new System.Windows.Forms.PictureBox();
            this.pipeBottom = new System.Windows.Forms.PictureBox();
            this.flappyBird = new System.Windows.Forms.PictureBox();
            this.ceiling = new System.Windows.Forms.PictureBox();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.endgametimer1 = new System.Windows.Forms.Timer(this.components);
            this.endgametimer2 = new System.Windows.Forms.Timer(this.components);
            this.timer4 = new System.Windows.Forms.Timer(this.components);
            this.timer5 = new System.Windows.Forms.Timer(this.components);
            this.soundTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.flappyBird2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeBottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.flappyBird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ceiling)).BeginInit();
            this.SuspendLayout();
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 40;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimerEvent);
            // 
            // scoreText
            // 
            this.scoreText.AutoSize = true;
            this.scoreText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(216)))), ((int)(((byte)(149)))));
            this.scoreText.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scoreText.ForeColor = System.Drawing.Color.Black;
            this.scoreText.Location = new System.Drawing.Point(7, 730);
            this.scoreText.Name = "scoreText";
            this.scoreText.Size = new System.Drawing.Size(560, 22);
            this.scoreText.TabIndex = 5;
            this.scoreText.Text = "1 Player: Hit R to Start                 X to Exit";
            this.scoreText.Click += new System.EventHandler(this.scoreText_Click);
            // 
            // gameTimer2
            // 
            this.gameTimer2.Interval = 40;
            this.gameTimer2.Tick += new System.EventHandler(this.gameTimerEvent2);
            // 
            // scoreText2
            // 
            this.scoreText2.AutoSize = true;
            this.scoreText2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(216)))), ((int)(((byte)(149)))));
            this.scoreText2.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scoreText2.ForeColor = System.Drawing.Color.Black;
            this.scoreText2.Location = new System.Drawing.Point(7, 759);
            this.scoreText2.Name = "scoreText2";
            this.scoreText2.Size = new System.Drawing.Size(285, 22);
            this.scoreText2.TabIndex = 7;
            this.scoreText2.Text = "2 Players: Hit P to Start";
            this.scoreText2.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // timer1
            // 
            this.timer1.Interval = 40;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // flappyBird2
            // 
            this.flappyBird2.Image = global::flappyBird.Properties.Resources.flappy4;
            this.flappyBird2.Location = new System.Drawing.Point(143, 419);
            this.flappyBird2.Name = "flappyBird2";
            this.flappyBird2.Size = new System.Drawing.Size(85, 57);
            this.flappyBird2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flappyBird2.TabIndex = 6;
            this.flappyBird2.TabStop = false;
            // 
            // ground
            // 
            this.ground.Image = global::flappyBird.Properties.Resources.ground;
            this.ground.Location = new System.Drawing.Point(-3, 712);
            this.ground.Name = "ground";
            this.ground.Size = new System.Drawing.Size(579, 78);
            this.ground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ground.TabIndex = 2;
            this.ground.TabStop = false;
            // 
            // pipeTop
            // 
            this.pipeTop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pipeTop.Image = global::flappyBird.Properties.Resources.pipeTop;
            this.pipeTop.Location = new System.Drawing.Point(380, -278);
            this.pipeTop.Name = "pipeTop";
            this.pipeTop.Size = new System.Drawing.Size(100, 569);
            this.pipeTop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pipeTop.TabIndex = 0;
            this.pipeTop.TabStop = false;
            // 
            // pipeBottom
            // 
            this.pipeBottom.Image = global::flappyBird.Properties.Resources.pipeBottom;
            this.pipeBottom.Location = new System.Drawing.Point(380, 487);
            this.pipeBottom.Name = "pipeBottom";
            this.pipeBottom.Size = new System.Drawing.Size(100, 479);
            this.pipeBottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pipeBottom.TabIndex = 3;
            this.pipeBottom.TabStop = false;
            this.pipeBottom.Click += new System.EventHandler(this.pipeBottom_Click);
            // 
            // flappyBird
            // 
            this.flappyBird.Image = global::flappyBird.Properties.Resources.flappy1;
            this.flappyBird.Location = new System.Drawing.Point(31, 319);
            this.flappyBird.Name = "flappyBird";
            this.flappyBird.Size = new System.Drawing.Size(85, 57);
            this.flappyBird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.flappyBird.TabIndex = 1;
            this.flappyBird.TabStop = false;
            // 
            // ceiling
            // 
            this.ceiling.Location = new System.Drawing.Point(-3, 0);
            this.ceiling.Name = "ceiling";
            this.ceiling.Size = new System.Drawing.Size(579, 10);
            this.ceiling.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ceiling.TabIndex = 4;
            this.ceiling.TabStop = false;
            // 
            // timer2
            // 
            this.timer2.Interval = 10;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // timer3
            // 
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // endgametimer1
            // 
            this.endgametimer1.Interval = 40;
            this.endgametimer1.Tick += new System.EventHandler(this.endgametimer1_Tick);
            // 
            // endgametimer2
            // 
            this.endgametimer2.Interval = 40;
            this.endgametimer2.Tick += new System.EventHandler(this.endgametimer2_Tick);
            // 
            // timer4
            // 
            this.timer4.Interval = 10;
            this.timer4.Tick += new System.EventHandler(this.timer4_Tick);
            // 
            // timer5
            // 
            this.timer5.Tick += new System.EventHandler(this.timer5_Tick);
            // 
            // soundTimer
            // 
            this.soundTimer.Interval = 275;
            this.soundTimer.Tick += new System.EventHandler(this.timer6_Tick);
            // 
            // form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(572, 790);
            this.Controls.Add(this.scoreText2);
            this.Controls.Add(this.scoreText);
            this.Controls.Add(this.flappyBird2);
            this.Controls.Add(this.ground);
            this.Controls.Add(this.pipeTop);
            this.Controls.Add(this.pipeBottom);
            this.Controls.Add(this.flappyBird);
            this.Controls.Add(this.ceiling);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gamekeyisdown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.gamekeyisup);
            ((System.ComponentModel.ISupportInitialize)(this.flappyBird2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ground)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pipeBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.flappyBird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ceiling)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pipeTop;
        private System.Windows.Forms.PictureBox flappyBird;
        private System.Windows.Forms.PictureBox ground;
        private System.Windows.Forms.PictureBox pipeBottom;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Label scoreText;
        private System.Windows.Forms.PictureBox flappyBird2;
        private System.Windows.Forms.Timer gameTimer2;
        private System.Windows.Forms.Label scoreText2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox ceiling;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Timer endgametimer1;
        private System.Windows.Forms.Timer endgametimer2;
        private System.Windows.Forms.Timer timer4;
        private System.Windows.Forms.Timer timer5;
        private System.Windows.Forms.Timer soundTimer;
    }
}

