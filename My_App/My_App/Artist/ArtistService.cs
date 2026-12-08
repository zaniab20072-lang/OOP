using Event_Management_System.cs.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Management_System.cs.Artist
{
    internal class ArtistService
    {
        // Linking With EventService And Artist repository

        private readonly ArtistRepository _repository;
        private readonly EventService _eventService;

        // Constructor for them

        public ArtistService()
        {
            _repository = new ArtistRepository();
            _eventService = new EventService();
        }

        // function To get All the Artist from Database

        public List<ArtistModel> GetAllArtists()
        {
            return _repository.GetAll();
        }

        //Function To Search An Artist By Name

        public ArtistModel SearchArtist(string artistName)
        {
            return _repository.GetArtistByName(artistName);
        }

        // Function To Add An Artist 

        public bool AddArtist(ArtistModel newArtist)
        {
            if (_eventService.SearchEvent(newArtist.ArtistEvent) == null)
            {
                return false;   // jis event mein artist add karna hai wo maujood nahi
            }
            if (_repository.GetArtistByName(newArtist.ArtistName) != null)
            {
                return false;   // is naam ka artist pehle se maujood hai
            }
            return _repository.Create(newArtist);
        }

        // Function TO Delete An Artist 

        public bool DeleteArtist(string artistName)
        {
            return _repository.Delete(artistName);
        }

        // Function To Update an Artist

        public bool UpdateArtist(string artistName, ArtistModel updateArtist)
        {
            if (_eventService.SearchEvent(updateArtist.ArtistEvent) == null)
            {
                return false;   // naya event maujood nahi
            }
            // naam badla ho aur naya naam kisi aur artist ka ho to rok do
            if (artistName != updateArtist.ArtistName && _repository.GetArtistByName(updateArtist.ArtistName) != null)
            {
                return false;
            }
            return _repository.Update(artistName, updateArtist);
        }

        //  Function To Generate the Report of the Total Payment We Are Giving to All Artists

        public List<string> ArtistReport()
        {
            List<ArtistModel> artists = _repository.GetAll();
            List<string> report = new List<string>();
            float Total = 0;
            for (int i = 0; i < artists.Count; i++)
            {
                report.Add(" Artist Name : " + artists[i].ArtistName + "\t Payment : " + artists[i].Payment);
                Total = Total + artists[i].Payment;
            }
            report.Add(" Total Payment : " + Total);
            return report;
        }

    }
}
