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
    public partial class FreeFacilitiesForm : Form
    {
        EventService service = new EventService();

        public FreeFacilitiesForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            dgvFacilities.DataSource = service.GetAllEvents();

            foreach (DataGridViewColumn col in dgvFacilities.Columns)
            {
                if (col.Name != "EventName" && col.Name != "FreeThings")
                {
                    col.Visible = false;
                }
            }

            dgvFacilities.Columns["EventName"].HeaderText = "Event";
            dgvFacilities.Columns["FreeThings"].HeaderText = "Free Facilities";
            dgvFacilities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacilities.RowHeadersVisible = false;
            dgvFacilities.ClearSelection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
