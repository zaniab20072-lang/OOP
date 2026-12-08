using Event_Management_System.cs.Artist;
using Event_Management_System.cs.Event;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Management_System.cs.Artist
{
    internal class ArtistRepository
    {
        public readonly string DbConnection = "Server=DESKTOP-CJLTFNE\\SQLEXPRESS;Database=Event_Management_System;Trusted_Connection=True;TrustServerCertificate=True;";

        // Function to Create Artists In Db

        public bool Create(ArtistModel newArtist)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO ARTIST (ArtistID, ArtistName, ArtistEvent, Payment, Description)" +
                               "VALUES (@ArtistID, @ArtistName, @ArtistEvent, @Payment, @Description)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ArtistID", newArtist.ArtistID);
                cmd.Parameters.AddWithValue("@ArtistName", newArtist.ArtistName);
                cmd.Parameters.AddWithValue("@ArtistEvent", newArtist.ArtistEvent);
                cmd.Parameters.AddWithValue("@Payment", newArtist.Payment);
                cmd.Parameters.AddWithValue("@Description", newArtist.Description);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // Function to delete from Db

        public bool Delete(string name)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM ARTIST WHERE ArtistName = @ArtistName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ArtistName", name);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // function to update from the Db

        public bool Update(string name, ArtistModel newArtist)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE ARTIST SET ArtistID = @ArtistID, ArtistName = @ArtistName, ArtistEvent = @ArtistEvent, Payment = @Payment," +
                    " Description = @Description WHERE ArtistName = @name";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@ArtistID", newArtist.ArtistID);
                cmd.Parameters.AddWithValue("@ArtistName", newArtist.ArtistName);
                cmd.Parameters.AddWithValue("@ArtistEvent", newArtist.ArtistEvent);
                cmd.Parameters.AddWithValue("@Payment", newArtist.Payment);
                cmd.Parameters.AddWithValue("@Description", newArtist.Description);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // function to get all artists from the Db

        public List<ArtistModel> GetAll()
        {
            List<ArtistModel> artists = new List<ArtistModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT ID,ArtistID, ArtistName, ArtistEvent, Payment, Description FROM ARTIST";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string artistID = reader["ArtistID"].ToString();
                    string artistName = reader["ArtistName"].ToString();
                    string artistEvent = reader["ArtistEvent"].ToString();
                    float payment = float.Parse(reader["Payment"].ToString());
                    string description = reader["Description"].ToString();

                    ArtistModel artist = new ArtistModel(artistID, artistName, artistEvent, payment, description);
                    artist.ID = int.Parse(reader["Id"].ToString());
                    artists.Add(artist);
                }
                reader.Close();
            }
            return artists;
        }

        // function to search artist by name from db

        public ArtistModel GetArtistByName(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT ID, ArtistID, ArtistName, ArtistEvent, Payment, Description FROM ARTIST WHERE ArtistName = @ArtistName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ArtistName", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string artistID = reader["ArtistID"].ToString();
                    string artistName = reader["ArtistName"].ToString();
                    string artistEvent = reader["ArtistEvent"].ToString();
                    float payment = float.Parse(reader["Payment"].ToString());
                    string description = reader["Description"].ToString();
                    ArtistModel artist = new ArtistModel(artistID, artistName, artistEvent, payment, description);
                    artist.ID = int.Parse(reader["Id"].ToString());
                    return artist;
                }
                else
                {
                    return null;
                }
            }
        }

    }
}
