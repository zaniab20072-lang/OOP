using Event_Management_System.cs.Artist;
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
    public partial class ArtistsForm : Form
    {
        ArtistService service = new ArtistService();
        EventService eventService = new EventService();
        string selectedName = "";

        public ArtistsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            LoadEventsInCombo();
            LoadGrid();
            dgvArtists.ClearSelection();
        }
        private void LoadGrid()
        {
            dgvArtists.DataSource = null;
            dgvArtists.DataSource = service.GetAllArtists();
            dgvArtists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArtists.RowHeadersVisible = false;
            dgvArtists.ClearSelection();
        }
        private void LoadEventsInCombo()
        {
            cmbArtistEvent.Items.Clear();
            List<EventModel> events = eventService.GetAllEvents();
            for (int i = 0; i < events.Count; i++)
            {
                cmbArtistEvent.Items.Add(events[i].EventName);
            }
        }
        private void ClearBoxes()
        {
            txtArtistID.Clear();
            txtArtistName.Clear();
            cmbArtistEvent.SelectedIndex = -1;
            txtPayment.Clear();
            txtDescription.Clear();
            selectedName = "";
        }

        private void dgvArtists_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ArtistModel a = (ArtistModel)dgvArtists.Rows[e.RowIndex].DataBoundItem;
            txtArtistID.Text = a.ArtistID;
            txtArtistName.Text = a.ArtistName;
            cmbArtistEvent.Text = a.ArtistEvent;
            txtPayment.Text = a.Payment.ToString();
            txtDescription.Text = a.Description;
            selectedName = a.ArtistName;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ArtistModel a = new ArtistModel(
                txtArtistID.Text,
                txtArtistName.Text,
                cmbArtistEvent.Text,
                int.Parse(txtPayment.Text),
                txtDescription.Text);

            if (service.AddArtist(a))
                MessageBox.Show("Artist added");
            else
                MessageBox.Show("Could not add: event not found or artist already exists");
            ClearBoxes();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (service.DeleteArtist(txtArtistName.Text))
                MessageBox.Show("Artist deleted");
            else
                MessageBox.Show("Artist not found");
            LoadGrid();
            ClearBoxes();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ArtistModel updated = new ArtistModel(
            txtArtistID.Text,
            txtArtistName.Text,
            cmbArtistEvent.Text,
            int.Parse(txtPayment.Text),
            txtDescription.Text);

            if (service.UpdateArtist(selectedName, updated))
                MessageBox.Show("Artist updated");
            else
                MessageBox.Show("Artist not found");
            LoadGrid();
            ClearBoxes();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ArtistModel a = service.SearchArtist(txtArtistName.Text);
            if (a == null)
            {
                MessageBox.Show("Artist not found");
                return;
            }
            txtArtistID.Text = a.ArtistID;
            cmbArtistEvent.Text = a.ArtistEvent;
            txtPayment.Text = a.Payment.ToString();
            txtDescription.Text = a.Description;
            selectedName = a.ArtistName;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBoxes();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
