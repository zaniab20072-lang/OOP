using Event_Management_System.cs.Artist;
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
    public partial class ViewArtistsForm : Form
    {
        ArtistService service = new ArtistService();
        public ViewArtistsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            dgvArtist.DataSource = service.GetAllArtists();
            dgvArtist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArtist.RowHeadersVisible = false;
            dgvArtist.Columns["Payment"].Visible = false;
            dgvArtist.ClearSelection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
