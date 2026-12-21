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

            lblText.Visible = false;       // purana label chhupao

            GlowLabel glow = new GlowLabel();
            glow.AutoSize = false;
            glow.BackColor = Color.Transparent;
            glow.Font = new Font("Segoe UI", 38f, FontStyle.Bold);

            // Title ke neeche, Go button ke upar, bilkul beech mein
            glow.Left = 0;
            glow.Width = this.ClientSize.Width;
            glow.Top = (int)(this.ClientSize.Height * 0.30);
            glow.Height = (int)(this.ClientSize.Height * 0.38);

            if (level == 1)
            {
                glow.Text = "LEVEL 1";
            }
            else
            {
                glow.Text = "WELL DONE!\nLEVEL " + level;
            }

            this.Controls.Add(glow);
            glow.BringToFront();

            // Go button bhi beech mein
            btnGo.Left = (this.ClientSize.Width - btnGo.Width) / 2;
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            this.Close();      // form band, ab game khule ga
        }

        private void lblText_Click(object sender, EventArgs e)
        {

        }
    }
}
