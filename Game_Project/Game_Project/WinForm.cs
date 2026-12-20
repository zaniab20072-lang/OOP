using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Game_Project
{
    public partial class WinForm : Form
    {
        public WinForm()
        {
            InitializeComponent();
            GameTheme.Apply(this);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();      // wapas start form par
        }
    }
}
