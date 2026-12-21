using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Game_Project
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
            GameTheme.Apply(this);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.Hide();                    // start form chhupao
            bool wonAll = true;             // teeno level jeet gayi?

            for (int level = 1; level <= 3; level++)
            {
                LevelForm lf = new LevelForm(level);

                if (lf.ShowDialog() != DialogResult.OK)    // X se band kiya to
                {
                    wonAll = false;
                    break;                                 // game nahi chale ga, wapas start form
                }

                Form1 game = new Form1(level);
                game.ShowDialog();

                if (game.Won == false)                 // haar gayi to ruk jao
                {
                    wonAll = false;
                    break;
                }
            }

            if (wonAll)
            {
                WinForm w = new WinForm();             // You Won wala form
                w.ShowDialog();
            }

            this.Show();                    // wapas start form par
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
