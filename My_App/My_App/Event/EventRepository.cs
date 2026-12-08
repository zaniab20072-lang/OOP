using Event_Management_System.cs.Event;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Event_Management_System.cs.Event
{
    internal class EventRepository
    {
        public readonly string DbConnection = "Server=DESKTOP-CJLTFNE\\SQLEXPRESS;Database=Event_Management_System;Trusted_Connection=True;TrustServerCertificate=True;";

        // Function to Create Events In Db

        public bool Create(EventModel newEvent)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO EVENT (EventID, EventName, EventDate, TotalSeats, TicketPrice, RemainingSeats, FreeThings)" +
                               "VALUES (@EventID, @EventName, @EventDate, @TotalSeats, @TicketPrice, @RemainingSeats, @FreeThings)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EventID", newEvent.EventID);
                cmd.Parameters.AddWithValue("@EventName", newEvent.EventName);
                cmd.Parameters.AddWithValue("@EventDate", newEvent.EventDate);
                cmd.Parameters.AddWithValue("@TotalSeats", newEvent.TotalSeats);
                cmd.Parameters.AddWithValue("@TicketPrice", newEvent.TicketPrice);
                cmd.Parameters.AddWithValue("@RemainingSeats", newEvent.RemainingSeats);
                cmd.Parameters.AddWithValue("@FreeThings", newEvent.FreeThings);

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
                string query = "DELETE FROM EVENT WHERE EventName = @EventName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EventName", name);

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

        public bool Update(string name, EventModel newEvent)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE EVENT SET EventID = @EventID, EventName = @EventName, EventDate = @EventDate, TotalSeats = @TotalSeats," +
                    " TicketPrice = @TicketPrice, RemainingSeats = @RemainingSeats, FreeThings = @FreeThings WHERE EventName = @name";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@EventID", newEvent.EventID);
                cmd.Parameters.AddWithValue("@EventName", newEvent.EventName);
                cmd.Parameters.AddWithValue("@EventDate", newEvent.EventDate);
                cmd.Parameters.AddWithValue("@TotalSeats", newEvent.TotalSeats);
                cmd.Parameters.AddWithValue("@TicketPrice", newEvent.TicketPrice);
                cmd.Parameters.AddWithValue("@RemainingSeats", newEvent.RemainingSeats);
                cmd.Parameters.AddWithValue("@FreeThings", newEvent.FreeThings);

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

            // function to get all events from the Db

            public List<EventModel> GetAll()
            {
                List<EventModel> events= new List<EventModel>();
                using (SqlConnection conn = new SqlConnection(DbConnection))
                {
                    string query = "SELECT ID, EventID, EventName, EventDate, TotalSeats, TicketPrice, RemainingSeats, FreeThings FROM EVENT";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string eventID = reader["EventID"].ToString();
                        string eventName = reader["EventName"].ToString();
                        string eventDate = reader["EventDate"].ToString();
                        int totalSeats = int.Parse(reader["TotalSeats"].ToString());
                        float ticketPrice = float.Parse(reader["TicketPrice"].ToString());
                        int remainingSeats = int.Parse(reader["RemainingSeats"].ToString());
                        string freeThings = reader["FreeThings"].ToString();
                       
                        EventModel ev =new EventModel(eventID, eventName, eventDate, totalSeats, ticketPrice, remainingSeats, freeThings);
                        ev.ID = int.Parse(reader["Id"].ToString());
                       events.Add(ev);
                    }
                   reader.Close();
                }
                return events;
            }
            
            // function to search evenr by name from db

           public EventModel GetEventByName(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT ID, EventID, EventName, EventDate, TotalSeats, TicketPrice, RemainingSeats, FreeThings FROM EVENT WHERE EventName = @EventName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EventName", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string eventID = reader["EventID"].ToString();
                    string eventName = reader["EventName"].ToString();
                    string eventDate = reader["EventDate"].ToString();
                    int totalSeats = int.Parse(reader["TotalSeats"].ToString());
                    float ticketPrice = float.Parse(reader["TicketPrice"].ToString());
                    int remainingSeats = int.Parse(reader["RemainingSeats"].ToString());
                    string freeThings = reader["FreeThings"].ToString();
                    EventModel ev = new EventModel(eventID, eventName, eventDate, totalSeats, ticketPrice, remainingSeats, freeThings);
                    ev.ID = int.Parse(reader["Id"].ToString()); 
                    return ev;
                }
                else
                {
                    return null;
                }
            }
           }


    }
}
