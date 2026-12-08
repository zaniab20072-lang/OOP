using Event_Management_System.cs.Booking_Customer;
using Event_Management_System.cs.Event;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Management_System.cs.Booking_Customer
{
    internal class BookingRepository
    {

        public readonly string DbConnection = "Server=DESKTOP-CJLTFNE\\SQLEXPRESS;Database=Event_Management_System;Trusted_Connection=True;TrustServerCertificate=True;";

        // Function to Create customers In Db

        public bool Create(BookingModel newBooking)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO CUSTOMER (CustomerName, BookingEvent, BookingSeats, TotalBill)" +
                               "VALUES (@CustomerName, @BookingEvent, @BookingSeats, @TotalBill)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerName", newBooking.CustomerName);
                cmd.Parameters.AddWithValue("@BookingEvent", newBooking.BookingEvent);
                cmd.Parameters.AddWithValue("@BookingSeats", newBooking.BookingSeats);
                cmd.Parameters.AddWithValue("@TotalBill", newBooking.TotalBill);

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

        public bool Delete(string Cname,string Ename)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM CUSTOMER WHERE CustomerName = @CustomerName AND BookingEvent = @BookingEvent";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerName", Cname);
                cmd.Parameters.AddWithValue("@BookingEvent", Ename);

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

        public bool Update(string Cname,string Ename, BookingModel newBookimg)

        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE CUSTOMER SET CustomerName = @CustomerName, BookingEvent = @BookingEvent, BookingSeats = @BookingSeats, TotalBill = @TotalBill WHERE CustomerName = @Cname AND BookingEvent = @Ename";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Cname", Cname);
                cmd.Parameters.AddWithValue("@Ename", Ename);
                cmd.Parameters.AddWithValue("@CustomerName", newBookimg.CustomerName);
                cmd.Parameters.AddWithValue("@BookingEvent", newBookimg.BookingEvent);
                cmd.Parameters.AddWithValue("@BookingSeats", newBookimg.BookingSeats);
                cmd.Parameters.AddWithValue("@TotalBill", newBookimg.TotalBill);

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


          // function to get all bookings from the Db

         public List<BookingModel> GetAll()
        {
            List<BookingModel> bookings = new List<BookingModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT ID, CustomerName, BookingEvent, BookingSeats, TotalBill FROM CUSTOMER";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string customerName = reader["CustomerName"].ToString();
                    string bookingEvent = reader["BookingEvent"].ToString();
                    int bookingSeats = int.Parse(reader["BookingSeats"].ToString());
                    float totalBill = float.Parse(reader["TotalBill"].ToString());

                    BookingModel booking = new BookingModel(customerName, bookingEvent, bookingSeats, totalBill);
                    booking.ID = int.Parse(reader["Id"].ToString());
                    bookings.Add(booking);
                }
                reader.Close();
            }
            return bookings;
        }

        // function to search booking by name from db

        public BookingModel GetBookingByName(string name)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT ID, CustomerName, BookingEvent, BookingSeats, TotalBill FROM CUSTOMER WHERE CustomerName = @CustomerName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerName", name);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string customerName = reader["CustomerName"].ToString();
                    string bookingEvent = reader["BookingEvent"].ToString();
                    int bookingSeats = int.Parse(reader["BookingSeats"].ToString());
                    float totalBill = float.Parse(reader["TotalBill"].ToString());
                    BookingModel booking = new BookingModel(customerName, bookingEvent, bookingSeats, totalBill);
                    booking.ID = int.Parse(reader["Id"].ToString());
                    return booking  ;
                }
                else
                {
                    return null;
                }
            }
        }
        // Function to save a feedback in Db

        public bool CreateFeedback(string feedback)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO FEEDBACK (FeedbackText) VALUES (@FeedbackText)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FeedbackText", feedback);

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

        // Function to get all feedbacks from Db

        public List<string> GetAllFeedback()
        {
            List<string> feedbacks = new List<string>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT FeedbackText FROM FEEDBACK";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    feedbacks.Add(reader["FeedbackText"].ToString());
                }
                reader.Close();
            }
            return feedbacks;
        }


    }
}
