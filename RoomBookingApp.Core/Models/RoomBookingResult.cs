using RoomBookingApp.Core.Domain.Enums;

namespace RoomBookingApp.Core.Models
{
    public class RoomBookingResult : RoomBookingBase
    {
        public int? RoomBookingId { get; set; }
        public RoomBookingResultFlag Flag { get; set; }
    }
}