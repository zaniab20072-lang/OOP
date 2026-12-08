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
    public partial class EventsForm : Form
    {
        string selectedName = "";
        EventService service = new EventService();

        public EventsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            LoadGrid();
            dgvEvents.ClearSelection();
        }

        private void LoadGrid()
        {
            dgvEvents.DataSource = null;
            dgvEvents.DataSource = service.GetAllEvents();

            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvEvents.Columns["FreeThings"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.ClearSelection();
        }

        private void ClearBoxes()
        {
            txtEventID.Clear();
            txtEventName.Clear();
            txtEventDate.Clear();
            txtTotalSeats.Clear();
            txtTicketPrice.Clear();
            txtRemainingSeats.Clear();
            txtFreeThings.Clear();
        }
        

        private void btnAdd_Click(object sender, EventArgs e)
        {
           EventModel ev = new EventModel(
           txtEventID.Text,
           txtEventName.Text,
           txtEventDate.Text,
           int.Parse(txtTotalSeats.Text),
           int.Parse(txtTicketPrice.Text),
           int.Parse(txtRemainingSeats.Text),
           txtFreeThings.Text);

            if (service.AddEvent(ev))
                MessageBox.Show("Event added");
            else
                MessageBox.Show("An event with this name already exists");
            LoadGrid();
            ClearBoxes();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (service.DeleteEvent(txtEventName.Text))
                MessageBox.Show("Event deleted");
            else
                MessageBox.Show("Event not found");
            LoadGrid();
            ClearBoxes();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBoxes();
            LoadGrid();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            EventModel ev = (EventModel)dgvEvents.Rows[e.RowIndex].DataBoundItem;
            txtEventID.Text = ev.EventID;
            txtEventName.Text = ev.EventName;
            txtEventDate.Text = ev.EventDate;
            txtTotalSeats.Text = ev.TotalSeats.ToString();
            txtTicketPrice.Text = ev.TicketPrice.ToString();
            txtRemainingSeats.Text = ev.RemainingSeats.ToString();
            txtFreeThings.Text = ev.FreeThings;

            selectedName = ev.EventName;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            EventModel updated = new EventModel(
            txtEventID.Text,
            txtEventName.Text,
            txtEventDate.Text,
            int.Parse(txtTotalSeats.Text),
            int.Parse(txtTicketPrice.Text),
            int.Parse(txtRemainingSeats.Text),
            txtFreeThings.Text);

            if (service.UpdateEvent(selectedName, updated))
                MessageBox.Show("Event updated");
            else
                MessageBox.Show("Event not found");

            LoadGrid();
            ClearBoxes();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            EventModel ev = service.SearchEvent(txtEventName.Text);

            if (ev == null)
            {
                MessageBox.Show("Event not found");
                return;
            }

            txtEventID.Text = ev.EventID;
            txtEventDate.Text = ev.EventDate;
            txtTotalSeats.Text = ev.TotalSeats.ToString();
            txtTicketPrice.Text = ev.TicketPrice.ToString();
            txtRemainingSeats.Text = ev.RemainingSeats.ToString();
            txtFreeThings.Text = ev.FreeThings;
            selectedName = ev.EventName;
        }

        private void btnManageArtist_Click(object sender, EventArgs e)
        {
            ArtistsForm f = new ArtistsForm();
            f.ShowDialog();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            dgvEvents.DataSource = null;
            dgvEvents.DataSource = service.SortEvent();
        }

        private void dgvEvents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
