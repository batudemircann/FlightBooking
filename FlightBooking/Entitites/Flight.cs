using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FlightBooking.Entitites
{
    public class Flight
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string FlightId { get; set; }
        public string FlightNumber { get; set; }
        public string AirlineCode { get; set; }
        public string DepartureAirportCode { get; set; } // IST
        public string DepartureAirportName { get; set; } // İstwwanbul Havalimanı
        public string ArrivalAirportCode { get; set; } // LHR
        public string ArrivalAirportName { get; set; }

        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int DurationMinutes { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal BasePrice { get; set; }

        public string Currency { get; set; } // USD, EUR, GBP, TRY
        public string Status { get; set; } 

    }
}
