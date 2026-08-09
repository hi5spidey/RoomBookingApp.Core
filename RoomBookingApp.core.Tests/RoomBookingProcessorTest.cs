using RoomBookingApp.Core.Models;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoomBookingApp.Core
{
    using Moq;
    using RoomBookingApp.Core.DataServices;
    using RoomBookingApp.Core.Domain;
    using RoomBookingApp.Core.Domain.Enums;
    //descriptive classname so that anybody can tell what the test is about.
    using RoomBookingApp.Core.Models;
    using RoomBookingApp.Core.Processors;
    public class RoomBookingProcessorTest
    {
        private RoomBookingRequestProcessor _processor;
        private RoomBookingRequest _request;
        private Mock<IRoomBookingService> _roomBookingServiceMock;
        private List<Room> _availableRooms;
        public RoomBookingProcessorTest()
        {
            //we made a single processor rather than new instances in each test to be more efficient
            //and avoid leaking memory.

            _request = new RoomBookingRequest
            {
                FullName = "Test Name",
                Email = "test@request.com",
                Date = new DateTime(2021, 10, 20)
            };
            _availableRooms = new List<Room>() { new Room() { Id = 1 } };//instructor does not want empty list...
            _roomBookingServiceMock = new Mock<IRoomBookingService>();
            _roomBookingServiceMock.Setup(q => q.GetAvailableRooms(_request.Date)).Returns(_availableRooms);
            _processor = new RoomBookingRequestProcessor(_roomBookingServiceMock.Object);
            
            
        }
        [Fact]
        public void Should_Return_Room_Booking_Response_With_Request_Values()
        {
            //Arrange - arrange the artifacts
            //var request = new RoomBookingRequest
            //{
            //    FullName = "Test Name",
            //    Email = "test@request.com",
            //    Date = new DateTime(2021, 10, 20)
            //};

            //var processor = new RoomBookingRequestProcessor();
            //Act

            RoomBookingResult result = _processor.BookRoom(_request);
            //Assert
            //standard Assert Version
            Assert.NotNull(result);
            Assert.Equal(_request.FullName, result.FullName);
            Assert.Equal(_request.Email, result.Email);
            Assert.Equal(_request.Date, result.Date);

            //shouldly version
            result.ShouldNotBeNull();//shouldly assert
            result.FullName.ShouldBe(_request.FullName);
            result.Email.ShouldBe(_request.Email);
            result.Date.ShouldBe(_request.Date);

        }

        [Fact]
        public void Should_Throw_Exception_For_Null_Request()
        {
            //var processor = new RoomBookingRequestProcessor();
            //Assert.Throws<ArgumentNullException>(() => processor.BookRoom(null));//classic           
            var exception = Should.Throw<ArgumentNullException>(() => _processor.BookRoom(null));//shouldly
            exception.ParamName.ShouldBe("bookingRequest");
        }

        [Fact]
        public void Should_Save_Room_Booking_Request()
        {
            RoomBooking saveRoomBooking = null;

            //here we setup our mock class to execute a lambda expression at Save execution
            _roomBookingServiceMock.Setup(q => q.Save(It.IsAny<RoomBooking>()))
                 .Callback<RoomBooking>(booking =>
                 {
                     saveRoomBooking = booking;
                 });

            RoomBookingResult result = _processor.BookRoom(_request);

            //Save was not called so if we execute now, its our red test, next we implement 
            //verify save was called once with Moq...
            _roomBookingServiceMock.Verify(q => q.Save(It.IsAny<RoomBooking>()), Times.Once);

            saveRoomBooking.ShouldNotBeNull();
            saveRoomBooking.FullName.ShouldBe(_request.FullName);
            saveRoomBooking.Email.ShouldBe(_request.Email);
            saveRoomBooking.Date.ShouldBe(_request.Date);
            saveRoomBooking.RoomId.ShouldBe(_availableRooms.First().Id);
        }

        [Fact]
        public void Should_Not_Save_Room_Booking_If_None_Avaialble()
        {
            _availableRooms.Clear();
            //arrange
            //act
            _processor.BookRoom(_request);
            //as an assertion (note => is lambda expression often called goes to operator)
            _roomBookingServiceMock.Verify(q => q.Save(It.IsAny<RoomBooking>()), Times.Never);
            //assert
        }
        [Theory]
        [InlineData( RoomBookingResultFlag.Failure, false)]//Inline data is feeding data scenarios into the test beforehand
        [InlineData( RoomBookingResultFlag.Success, true)]//infer expected result based on this data
        public void Should_Return_SuccessOrFailure_Flag_In_Result(RoomBookingResultFlag bookingSuccessFlag, bool isAvailable)
        {
            if (!isAvailable)
            {
                _availableRooms.Clear();
            }
            RoomBookingResult result = _processor.BookRoom(_request);
            bookingSuccessFlag.ShouldBe(result.Flag);
        }
        [Theory]
        [InlineData(1,true)]
        [InlineData(null, false)]//must be nullable use int?
        public void Should_Return_RoomBookingID_In_Result(int? roomBookingID, bool isAvailable)
        {
            if (!isAvailable)
            {
                _availableRooms.Clear();
            }
            else
            {
                //here we setup our mock class to execute a lambda expression at Save execution
                _roomBookingServiceMock.Setup(q => q.Save(It.IsAny<RoomBooking>()))
                     .Callback<RoomBooking>(booking =>
                     {
                         booking.Id = roomBookingID.Value;
                     });
            }
            var result = _processor.BookRoom(_request);
            result.RoomBookingId.ShouldBe(roomBookingID);
        }
    }
}
