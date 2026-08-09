using RoomBookingApp.Core.Domain;
using RoomBookingApp.Core.Models;
using RoomBookingApp.Core.DataServices;
namespace RoomBookingApp.Core.Processors
{
    public class RoomBookingRequestProcessor
    {
        private IRoomBookingService _roomBookingService;

        //we have setup our RoomBookingRequestProcessor constructor with an object of interface IRoomBookingService so that we can use
        //dependency injection to send any object here as long as it implements IRoomBookingService....
        public RoomBookingRequestProcessor(IRoomBookingService roomBookingService)
        {
            _roomBookingService = roomBookingService;
        }

        public RoomBookingResult BookRoom(RoomBookingRequest bookingRequest)
        {
            //This was added to pass our unit test Should_Throw_Exception_For_Null_Request()!
            if (bookingRequest is null)
            {
                throw new ArgumentNullException(nameof(bookingRequest));//now unit test passes!
            }
            var availableRooms = _roomBookingService.GetAvailableRooms(bookingRequest.Date);
            var result = CreateRoomBookingObject<RoomBookingResult>(bookingRequest);
            if (availableRooms.Any())
            {
                Room room = availableRooms.First();
                RoomBooking roomBooking = CreateRoomBookingObject<RoomBooking>(bookingRequest);
                roomBooking.RoomId = room.Id;
                _roomBookingService.Save(roomBooking);
                result.RoomBookingId = roomBooking.Id;
                result.Flag = Domain.Enums.RoomBookingResultFlag.Success;
            }
            else
            {
                result.Flag = Domain.Enums.RoomBookingResultFlag.Failure;
            }
            return result;
        }
        //below using generic with constraint of base class must be RoomBookingBase and support new()
        private static TRoomBooking CreateRoomBookingObject<TRoomBooking>(RoomBookingRequest bookingRequest) where 
            TRoomBooking : RoomBookingBase , new()
        {
            return new TRoomBooking
            {
                FullName = bookingRequest.FullName,
                Email = bookingRequest.Email,
                Date = bookingRequest.Date
            };
        }
    }
}