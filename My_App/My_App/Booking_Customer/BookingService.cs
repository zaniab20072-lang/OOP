using Event_Management_System.cs.Artist;
using Event_Management_System.cs.Event;
using Event_Management_System.cs.Booking_Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Management_System.cs.Booking_Customer
{
    internal class BookingService
    {
        // Getting or Linking With Event Serive And Booking Repository

        private readonly BookingRepository _repository;
        private readonly EventService _eventService;

        // making Consturcotr of them now for BookingSerive

        public BookingService()
        {
            _repository = new BookingRepository();
            _eventService = new EventService();
        }

        // Function To Get All the Bookings 
        public List<BookingModel> GetAllBookings()
        {
            return _repository.GetAll();
        }

        // Function To Book A Ticket For A customer 

        public string BookTickets(String customerName, string eventName, int seats)
        {
            EventModel ev = _eventService.SearchEvent(eventName);
            if (ev == null)
            {
                return " Event Not Found ";
            }
            if (seats <= 0)
            {
                return " Please Enter Valid Seats ";
            }
            if (ev.RemainingSeats < seats)
            {
                return " Not Enough Seats are Avialable ";
            }
            float totalPrice = seats * ev.TicketPrice;
            BookingModel booking = new BookingModel(customerName, eventName, seats, totalPrice);
            if (!_repository.Create(booking))
            {
                return " Booking Failed ";
            }
            ev.RemainingSeats -= seats;
            _eventService.UpdateEvent(eventName, ev);
            return " Tickets Booked Successfully ! ";
        }


        // Function To Generate Tickets

        public BookingModel GenerateTicket(string customerName, string eventName)
        {
            List<BookingModel> bookings = _repository.GetAll();
            for (int i = 0; i < bookings.Count; i++)
            {
                if (bookings[i].CustomerName == customerName && bookings[i].BookingEvent == eventName)
                {
                    return bookings[i];
                }
            }
            return null;
        }

        // Function to cancel seats 
        public string CancelSeats(string customerName, string eventName, int cancelSeats)
        {
            BookingModel booking = null;
            List<BookingModel> bookings = _repository.GetAll();
            for (int i = 0; i < bookings.Count; i++)
            {
                if (bookings[i].CustomerName == customerName && bookings[i].BookingEvent == eventName)
                {
                    booking = bookings[i];
                    break;
                }
            }
            if (booking == null)
            {
                return " Booking Not Found ";
            }
            if (cancelSeats <= 0 || cancelSeats > booking.BookingSeats)
            {
                return " You Cannot Cancel Seats more than Booked Seats ";
            }
            EventModel ev = _eventService.SearchEvent(eventName);
            if (ev == null)
            {
                return " Event Not Found ";
            }
            ev.RemainingSeats += cancelSeats;
            _eventService.UpdateEvent(eventName, ev);

            booking.BookingSeats -= cancelSeats;
            booking.TotalBill = booking.BookingSeats * ev.TicketPrice;
            if (booking.BookingSeats == 0)
            {
                _repository.Delete(customerName, eventName);
            }
            else
            {
                _repository.Update(customerName, eventName, booking);
            }
            return " Seats Cancel Successfully ! ";
        }

        // Fucntion To Add FeedBack 

        public void AddFeedBack(string feedBack)
        {
            _repository.CreateFeedback(feedBack);
        }

        // Function To Get or see All the Feedbacks

        public List<String> GetAllFeedBack()
        {
            return _repository.GetAllFeedback();
        }

    }
}