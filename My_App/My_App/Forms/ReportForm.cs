using Event_Management_System.cs.Event;
using Event_Management_System.cs.Artist;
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
    public partial class ReportForm : Form
    {
        EventService eventService = new EventService();
        ArtistService artistService = new ArtistService();
        public ReportForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnEventReport_Click(object sender, EventArgs e)
        {
            txtReport.Text = string.Join(Environment.NewLine, eventService.EventReport());
        }

        private void btnArtistReport_Click(object sender, EventArgs e)
        {
            txtReport.Text = string.Join(Environment.NewLine, artistService.ArtistReport());
        }

        private void btnSortevents_Click(object sender, EventArgs e)
        {
            List<EventModel> sorted = eventService.SortEvent();
            string text = "";
            for (int i = 0; i < sorted.Count; i++)
            {
                text = text + sorted[i].EventName + "  -  Rs. " + sorted[i].TicketPrice + Environment.NewLine;
            }
            txtReport.Text = text;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
