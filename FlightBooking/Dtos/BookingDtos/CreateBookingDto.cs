using FlightBooking.Dtos.PassangerDtos;

namespace FlightBooking.Dtos.BookingDtos
{
    public class CreateBookingDto
    {
        public string FlightId { get; set; }
        public List<CreatePassangerDto> Passengers { get; set; }
        public string ContactName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
    }
}
