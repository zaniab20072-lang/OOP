using Event_Management_System.cs.Event;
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
    public partial class SearchEventForm : Form
    {
        EventService service = new EventService();
        public SearchEventForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtEventName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter an event name");
                return;
            }

            EventModel ev = service.SearchEvent(txtEventName.Text);

            if (ev == null)
            {
                txtResult.Text = "Event not found.";
                return;
            }

            txtResult.Text =
                "==============================================================================\n"+
                "\n      Event ID        : " + ev.EventID + Environment.NewLine +
                "       Event Name      : " + ev.EventName + Environment.NewLine +
                "       Date            : " + ev.EventDate + Environment.NewLine +
                "       Total Seats     : " + ev.TotalSeats + Environment.NewLine +
                "       Remaining Seats : " + ev.RemainingSeats + Environment.NewLine +
                "       Ticket Price    : " + ev.TicketPrice + Environment.NewLine +
                "       Free Things     : " + ev.FreeThings+
                "\n==============================================================================";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
