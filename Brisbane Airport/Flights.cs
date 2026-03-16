using System;
namespace Brisbane_Airport
{
    /// <summary>
    /// Flights (parent class)
    /// split into two sub classes
    /// records the current flight currently in the system
    /// </summary>
    public class Flight
    {
        public string PlaneID = "";
        public string Airline = "";
        public string City = "";
        public string FlightID = "";
        public string FlightTime = "";
        public string FlightDate = "";
        /// <summary>
        /// Arriving Flight (sub class)
        /// records the current arriving flight of currently being used for information
        /// </summary>
        public class ArrivingFlight : Flight
        {
            /// <summary>
            /// correlates inputted information with class information for an arriving flight
            /// </summary>
            /// <param name="planeID"></param>
            /// <param name="airline"></param>
            /// <param name="departingCity"></param>
            /// <param name="flightID"></param>
            /// <param name="flightArrivalTime"></param>
            /// <param name="flightArrivalDate"></param>
            public ArrivingFlight(string planeID, string airline, string departingCity, string flightID, string flightArrivalTime, string flightArrivalDate)
            {
                PlaneID = planeID;
                Airline = airline;
                City = departingCity;
                FlightID = flightID;
                FlightTime = flightArrivalTime;
                FlightDate = flightArrivalDate;
            }
        }
        /// <summary>
        /// Departing Flight (sub class)
        /// records the current departing flight of currently being used for information
        /// </summary>
        public class DepartingFlight : Flight
        {
            /// <summary>
            /// correlates inputted information with class information for a departing flight
            /// </summary>
            /// <param name="planeID"></param>
            /// <param name="airline"></param>
            /// <param name="arrivingCity"></param>
            /// <param name="flightID"></param>
            /// <param name="flightDepartureTime"></param>
            /// <param name="flightDepartureDate"></param>
            public DepartingFlight(string planeID, string airline, string arrivingCity, string flightID, string flightDepartureTime, string flightDepartureDate)
            {
                PlaneID = planeID;
                Airline = airline;
                City = arrivingCity;
                FlightID = flightID;
                FlightTime = flightDepartureTime;
                FlightDate = flightDepartureDate;
            }

        }
        /// <summary>
        /// methods to return flight PlaneID
        /// </summary>
        /// <returns>PlaneID</returns>
        public string GetPlaneID()
        {
            return PlaneID;
        }
        /// <summary>
        /// methods to return flight Airline
        /// </summary>
        /// <returns>Airline</returns>
        public string GetAirline()
        {
            return Airline;
        }
        /// <summary>
        /// methods to return flight City
        /// </summary>
        /// <returns>City</returns>
        public string GetCity()
        {
            return City;
        }
        /// <summary>
        /// methods to return flight FlightID
        /// </summary>
        /// <returns>FlightID</returns>
        public string GetFlightID()
        {
            return FlightID;
        }
        /// <summary>
        /// methods to return flight FlightTime
        /// </summary>
        /// <returns>FlightTime</returns>
        public string GetTime()
        {
            return FlightTime;
        }
        /// <summary>
        /// methods to return flight FlightDate
        /// </summary>
        /// <returns>FlightDate</returns>
        public string GetDate()
        {
            return FlightDate;
        }

    }
}
