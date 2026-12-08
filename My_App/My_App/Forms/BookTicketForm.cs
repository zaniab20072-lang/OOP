using Event_Management_System.cs.Event;
using Event_Management_System.cs.Booking_Customer;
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
    public partial class BookTicketForm : Form
    {
        BookingService bookingService = new BookingService();
        EventService eventService = new EventService();

        public BookTicketForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            LoadEventsInCombo();
        }

        private void LoadEventsInCombo()
        {
            cmbSelectEvents.Items.Clear();
            List<EventModel> events = eventService.GetAllEvents();
            for (int i = 0; i < events.Count; i++)
            {
                cmbSelectEvents.Items.Add(events[i].EventName);
            }
        }

        private void ShowEventInfo()
        {
            EventModel ev = eventService.SearchEvent(cmbSelectEvents.Text);
            if (ev == null)
            {
                lblPrice.Text = "-";
                lblRemaining.Text = "-";
                return;
            }
            lblPrice.Text = ev.TicketPrice.ToString();
            lblRemaining.Text = ev.RemainingSeats.ToString();
        }

        private void cmbSelectEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowEventInfo();
        }

        private void btnBookNow_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "" || cmbSelectEvents.Text == "")
            {
                MessageBox.Show("Please enter your name and select an event");
                return;
            }

            int seats;
            if (!int.TryParse(txtNoOfSeats.Text, out seats))
            {
                MessageBox.Show("Itni seats nahi hain! Lagta hai poora mohalla aa raha hai. 😅");
                return;
            }
            else { MessageBox.Show("Seats pakki! 🎟️ Ab bas time par aa jana, aur dost ko bhi le aana"); }

            string result = bookingService.BookTickets(txtCustomerName.Text, cmbSelectEvents.Text, seats);
            MessageBox.Show(result);

            ShowEventInfo();
            txtNoOfSeats.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
