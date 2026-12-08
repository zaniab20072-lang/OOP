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
    public partial class CustomersForm : Form
    {
        public CustomersForm()
        {
            InitializeComponent();
            Theme.ApplyMenu(this);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void btnViewEvents_Click(object sender, EventArgs e)
        {
            ViewEventsForm f = new ViewEventsForm();
            f.ShowDialog();
        }

        private void btnBookTickets_Click(object sender, EventArgs e)
        {
            BookTicketForm f = new BookTicketForm();
            f.ShowDialog();
        }

        private void btnGenerateTciket_Click(object sender, EventArgs e)
        {
            GenerateTicketForm f = new GenerateTicketForm();
            f.ShowDialog();

        }

        private void btnCancelSeats_Click(object sender, EventArgs e)
        {
            CancelSeatForm f = new CancelSeatForm();
            f.ShowDialog();
        }

        private void btnGiveFeedBack_Click(object sender, EventArgs e)
        {
            FeedBackForm f = new FeedBackForm();
            f.ShowDialog();
        }

        private void BtnViewArtists_Click(object sender, EventArgs e)
        {
            ViewArtistsForm f = new ViewArtistsForm();
            f.ShowDialog();
        }

        private void btnSearchEvent_Click(object sender, EventArgs e)
        {
            SearchEventForm f = new SearchEventForm();
            f.ShowDialog();
        }

        private void btnFacilities_Click(object sender, EventArgs e)
        {
            FreeFacilitiesForm f = new FreeFacilitiesForm();
            f.ShowDialog();
        }
    }
}
