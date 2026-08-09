using System;
using System.Collections.Generic;
using System.Text;
using RoomBookingApp.Core.Models;
namespace RoomBookingApp.Core.Domain
{
    public class RoomBooking : RoomBookingBase
    {
        //Need a class to be able to massage data for database....database layer
        public int RoomId { get; set; }
        public int Id { get; set; }
    }
}
