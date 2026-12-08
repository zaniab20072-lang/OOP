using Event_Management_System.cs.Booking_Customer;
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
    public partial class GenerateTicketForm : Form
    {
        EventService eventService = new EventService();

        public GenerateTicketForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            List<EventModel> events = eventService.GetAllEvents();
            for (int i = 0; i < events.Count; i++)
            {
                cmbEvent.Items.Add(events[i].EventName);
            }
        }

        BookingService service = new BookingService();

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            BookingModel b = service.GenerateTicket(txtCustomerName.Text, cmbEvent.Text);

            if (b == null)
            {
                txtTicket.Text = "No booking found for this name.";
                return;
            }

            txtTicket.Text =
                "=============== EVENT TICKET ================" + Environment.NewLine +
                "     Customer : " + b.CustomerName + Environment.NewLine +
                "     Event    : " + b.BookingEvent + Environment.NewLine +
                "     Seats    : " + b.BookingSeats + Environment.NewLine +
                "     Total    : " + b.TotalBill + Environment.NewLine +
                "============================================";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGenerateTicket_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "" || cmbEvent.Text == "")
            {
                MessageBox.Show("Please enter your name and select an event");
                return;
            }
            BookingModel b = service.GenerateTicket(txtCustomerName.Text, cmbEvent.Text); btnGenerate_Click(sender, e);
        }
    }
}
