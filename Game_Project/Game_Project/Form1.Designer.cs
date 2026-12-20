namespace Game_Project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            myPlayer = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)myPlayer).BeginInit();
            SuspendLayout();
            // 
            // myPlayer
            // 
            myPlayer.BackColor = Color.Transparent;
            myPlayer.Image = Properties.Resources.playerShip2_red;
            myPlayer.Location = new Point(392, 365);
            myPlayer.Name = "myPlayer";
            myPlayer.Size = new Size(127, 89);
            myPlayer.SizeMode = PictureBoxSizeMode.StretchImage;
            myPlayer.TabIndex = 0;
            myPlayer.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.FormImg;
            ClientSize = new Size(889, 466);
            Controls.Add(myPlayer);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)myPlayer).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox myPlayer;
        private System.Windows.Forms.Timer timer1;
    }
}
