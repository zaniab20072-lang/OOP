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
    public partial class ViewBookingsForm : Form
    {
        BookingService service = new BookingService();
        public ViewBookingsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            dgvBookings.DataSource = service.GetAllBookings();
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.ClearSelection();
            dgvBookings.ClearSelection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
