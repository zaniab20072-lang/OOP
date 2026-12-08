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
    public partial class CancelSeatForm : Form
    {
        BookingService bookingService = new BookingService();
        EventService eventService = new EventService();
        public CancelSeatForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            List<EventModel> events = eventService.GetAllEvents();
            for (int i = 0; i < events.Count; i++)
            {
                cmbSelectEvents.Items.Add(events[i].EventName);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "" || cmbSelectEvents.Text == "")
            {
                MessageBox.Show("Please enter your name and select an event");
                return;
            }

            int seats;
            if (!int.TryParse(txtCancelSeats.Text, out seats))
            {
                MessageBox.Show("Please enter a valid number of seats");
                return;
            }
            
            
             if (seats <= 0)
                {
                    MessageBox.Show("Please enter a valid number of seats");
                    return;
                }
            else
            {
                MessageBox.Show("Seats cancelled successfully");
            }

            

            string result = bookingService.CancelSeats(txtCustomerName.Text, cmbSelectEvents.Text, seats);
            MessageBox.Show(result);
            txtCancelSeats.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancelSeats_Click(object sender, EventArgs e)
        {
            btnCancel_Click(sender, e);
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
