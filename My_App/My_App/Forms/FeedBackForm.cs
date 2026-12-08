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
    public partial class FeedBackForm : Form
    {
        BookingService service = new BookingService();
        public FeedBackForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtFeedback.Text.Trim() == "")
            {
                MessageBox.Show("Please write your feedback first");
                return;
            }

            service.AddFeedBack(txtFeedback.Text);
            MessageBox.Show("Shukriya! Hum ne aap ki baat parh li");
            txtFeedback.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
