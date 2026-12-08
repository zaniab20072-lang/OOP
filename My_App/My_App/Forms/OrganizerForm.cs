using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_App.Forms
{
    public partial class OrganizerForm : Form
    {
        public OrganizerForm()
        {
            InitializeComponent();
            Theme.ApplyMenu(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.BackColor = Color.FromArgb(255, 128, 0);
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            EventsForm f = new EventsForm();
            f.ShowDialog();
        }

        private void btnArtists_Click(object sender, EventArgs e)
        {
            ArtistsForm f = new ArtistsForm();
            f.ShowDialog();
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            ViewBookingsForm f = new ViewBookingsForm();
            f.ShowDialog();
        }

        private void btnFeedBack_Click(object sender, EventArgs e)
        {
            ViewFeedBackForm f = new ViewFeedBackForm();
            f.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm f = new ReportForm();
            f.ShowDialog();
        }
    }
}
