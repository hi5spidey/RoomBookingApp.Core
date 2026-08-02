using RoomBookingApp.Core.DomainModels;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace RoomBookingApp.Core
{
    //descriptive classname so that anybody can tell what the test is about.
    using RoomBookingApp.Core.DomainModels;
    using RoomBookingApp.Core.Processors;
    public class RoomBookingProicessorTest
    {
        [Fact]
        public void Should_Return_Room_Booking_Response_With_Request_Values()
        {
            //Arrange - arrange the artifacts
            var request = new RoomBookingRequest
            {
                FullName = "Test Name",
                Email = "test@request.com",
                Date = new DateTime(2021, 10, 20)
            };

            var processor = new RoomBookingRequestProcessor();
            //Act

            RoomBookingResult result = processor.BookRoom(request);
            //Assert
            //standard Assert Version
            Assert.NotNull(result);
            Assert.Equal(request.FullName, result.FullName);
            Assert.Equal(request.Email, result.Email);
            Assert.Equal(request.Date, result.Date);

            //shouldly version
            result.ShouldNotBeNull();//shouldly assert
            result.FullName.ShouldBe(request.FullName);
            result.Email.ShouldBe(request.Email);
            result.Date.ShouldBe(request.Date);

        }
    }
}
