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
    public partial class ViewFeedBackForm : Form
    {
        BookingService service = new BookingService();
        public ViewFeedBackForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            listFeedback.BackColor = ColorTranslator.FromHtml("#EDE4FF");   // halka lavender
            listFeedback.ForeColor = ColorTranslator.FromHtml("#171321");   // gehra text
            listFeedback.Font = new Font("Segoe UI", 11f);
            listFeedback.BorderStyle = BorderStyle.None;
            List<string> feedbacks = service.GetAllFeedBack();
            for (int i = 0; i < feedbacks.Count; i++)
            {
                listFeedback.Items.Add(feedbacks[i]);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
