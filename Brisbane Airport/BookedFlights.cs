using System;
namespace Brisbane_Airport
{
    /// <summary>
    /// Booked Flights (parent class)
    /// split into two sub classes
    /// records the current booked flights of the user the system is currently using for information
    /// </summary>
    public class BookedFlight
    {
        //EmailAndFlightID - the unique identifier made from the current user's email, flightID and the flight status
        public string EmailAndFlightID = "";
        public string Email = "";
        public string PlaneID = "";
        public string Airline = "";
        public string City = "";
        public string FlightID = "";
        public string FlightTime = "";
        public string FlightDate = "";
        public string Seat = "";

        /// <summary>
        /// Booked Arriving Flight (sub class)
        /// records the current booked arriving flight of the user currently logged in
        /// </summary>
        public class BookedArrivingFlight : BookedFlight
        {
            /// <summary>
            /// correlates inputted information with class information for a booked arriving flight
            /// </summary>
            /// <param name="emailAndFlightID"></param>
            /// <param name="email"></param>
            /// <param name="planeID"></param>
            /// <param name="airline"></param>
            /// <param name="departingCity"></param>
            /// <param name="flightID"></param>
            /// <param name="flightArrivalTime"></param>
            /// <param name="flightArrivalDate"></param>
            /// <param name="seat"></param>
            public BookedArrivingFlight(string emailAndFlightID, string email, string planeID, string airline, string departingCity, string flightID, string flightArrivalTime, string flightArrivalDate, string seat)
            {
                EmailAndFlightID = emailAndFlightID;
                Email = emailAndFlightID;
                PlaneID = planeID;
                Airline = airline;
                City = departingCity;
                FlightID = flightID;
                FlightTime = flightArrivalTime;
                FlightDate = flightArrivalDate;
                Seat = seat;
            }
        }
        /// <summary>
        /// Booked Departing Flight (sub class)
        /// records the current booked departing flight of the user currently logged in
        /// </summary>
        public class BookedDepartingFlight : BookedFlight
        {
            /// <summary>
            /// correlates inputted information with class information for a booked departing flight
            /// </summary>
            /// <param name="emailAndFlightID"></param>
            /// <param name="email"></param>
            /// <param name="planeID"></param>
            /// <param name="airline"></param>
            /// <param name="arrivingCity"></param>
            /// <param name="flightID"></param>
            /// <param name="flightDepartureTime"></param>
            /// <param name="flightDepartureDate"></param>
            /// <param name="seat"></param>
            public BookedDepartingFlight(string emailAndFlightID, string email, string planeID, string airline, string arrivingCity, string flightID, string flightDepartureTime, string flightDepartureDate, string seat)
            {
                EmailAndFlightID = emailAndFlightID;
                Email = emailAndFlightID;
                PlaneID = planeID;
                Airline = airline;
                City = arrivingCity;
                FlightID = flightID;
                FlightTime = flightDepartureTime;
                FlightDate = flightDepartureDate;
                Seat = seat;
            }

        }
        /// <summary>
        /// methods to return user's booked flight EmailAndFlightID
        /// </summary>
        /// <returns>EmailAndFlightID/returns>
        public string GetEmailAndFlightID()
        {
            return EmailAndFlightID;
        }
        /// <summary>
        /// methods to return user's booked flight Email
        /// </summary>
        /// <returns>Email</returns>
        public string GetEmail()
        {
            return Email;
        }
        /// <summary>
        /// methods to return user's booked flight PlaneID
        /// </summary>
        /// <returns>PlaneID</returns>
        public string GetPlaneID()
        {
            return PlaneID;
        }
        /// <summary>
        /// methods to return user's booked flight Airline
        /// </summary>
        /// <returns>Airline</returns>
        public string GetAirline()
        {
            return Airline;
        }
        /// <summary>
        /// methods to return user's booked flight City
        /// </summary>
        /// <returns>City</returns>
        public string GetCity()
        {
            return City;
        }
        /// <summary>
        /// methods to return user's booked flight  FlightID 
        /// </summary>
        /// <returns>FlightID</returns>
        public string GetFlightID()
        {
            return FlightID;
        }
        /// <summary>
        /// methods to return user's booked flight Time
        /// </summary>
        /// <returns>Time</returns>
        public string GetTime()
        {
            return FlightTime;
        }
        /// <summary>
        /// methods to return user's booked flight Date
        /// </summary>
        /// <returns>Date</returns>
        public string GetDate()
        {
            return FlightDate;
        }
        /// <summary>
        /// methods to return user's booked flight Seat
        /// </summary>
        /// <returns>Seat</returns>
        public string GetSeat()
        {
            return Seat;
        }
    }
}