using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Game_Project
{
    public partial class LevelForm : Form
    {
        public LevelForm(int level)
        {
            InitializeComponent();
            GameTheme.Apply(this);

            if (level == 1)
            {
                lblText.Text = "Level 1";
            }
            else
            {
                lblText.Text = "Well done! You completed Level " + (level - 1) + "\nNow Level " + level;
            }
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            this.Close();      // form band, ab game khule ga
        }
    }
}
