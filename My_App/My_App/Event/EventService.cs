using Event_Management_System.cs.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Management_System.cs.Event
{
    internal class EventService
    {
        // connecting with the repo of Event
        private readonly EventRepository _repository;

        // Constructor of the Event Service

        public EventService()
        {
            _repository = new EventRepository();
        }

        // Function to get All the Events From the File

        public List<EventModel> GetAllEvents()
        {
            return _repository.GetAll();
        }

        //Function To Search Event By it's Name

        public EventModel SearchEvent(string eventName)
        {
            return _repository.GetEventByName(eventName);
        }

        // Funtion To Add an Event
        public bool AddEvent(EventModel newEvent)
        {
            if (_repository.GetEventByName(newEvent.EventName) != null)
            {
                return false;   // is naam ka event pehle se maujood hai
            }
            return _repository.Create(newEvent);
        }

        // Function To Delete An Event 


        public bool DeleteEvent(string eventName)
        {
            return _repository.Delete(eventName);
        }


        // Function To Update an Event
        public bool UpdateEvent(string eventName, EventModel updateEvent)
        {
            // naam badla ho aur naya naam kisi aur event ka ho to rok do
            if (eventName != updateEvent.EventName && _repository.GetEventByName(updateEvent.EventName) != null)
            {
                return false;
            }
            return _repository.Update(eventName, updateEvent);
        }

        // Function To Sort Event By It's Highest ticketPrice

        public List<EventModel> SortEvent()
        {
            List<EventModel> events = _repository.GetAll();
            for (int i = 0; i < events.Count - 1; i++)
            {
                for (int j = i + 1; j < events.Count; j++)
                {
                    if (events[i].TicketPrice < events[j].TicketPrice)
                    {
                        EventModel temp = events[i];
                        events[i] = events[j];
                        events[j] = temp;
                    }
                }
            }
            return events;   // database mein save nahi kare ga ye ab, sirf sorted list wapas bheje ga one time view ke liye 
        }

        // Function To get Reports 

        public List<string> EventReport()
        {
            List<EventModel> events = _repository.GetAll();
            List<string> reports = new List<string>();
            for (int i = 0; i < events.Count; i++)
            {
                int booked = events[i].TotalSeats - events[i].RemainingSeats;
                float revenue = booked * events[i].TicketPrice;
                reports.Add(" Event Name : " + events[i].EventName + "\t Booked Seat : " + booked + "\t Revenue : " + revenue);
            }
            return reports;
        }

        // Function To Swap Ticket Prices of Two Events

        public bool SwapTicketPrices(string eventName1, string eventName2)
        {
            if (eventName1 == eventName2)
            {
                return false;   // ek hi event ki price swap nahi hoti
            }

            EventModel e1 = _repository.GetEventByName(eventName1);
            EventModel e2 = _repository.GetEventByName(eventName2);

            if (e1 == null || e2 == null)
            {
                return false;   // dono mein se koi event nahi mila
            }

            var temp = e1.TicketPrice;
            e1.TicketPrice = e2.TicketPrice;
            e2.TicketPrice = temp;

            bool first = _repository.Update(eventName1, e1);
            bool second = _repository.Update(eventName2, e2);

            return first && second;
        }

    }
}