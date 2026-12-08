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
    public partial class ViewEventsForm : Form
    {
        EventService service = new EventService();

        public ViewEventsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            dgvEvents.DataSource = service.GetAllEvents();
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvEvents.Columns["FreeThings"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.ClearSelection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
