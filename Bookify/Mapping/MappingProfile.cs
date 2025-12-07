using AutoMapper;
using Bookify.Core.DTOs.Booking;
using Bookify.Core.DTOs.Payment;
using Bookify.Core.DTOs.RoomType;
using Bookify.Core.DTOs;
using Bookify.Core.DTOs.Auth;
using Bookify.Core.DTOs.Room;
using Bookify.Core.Entities;


namespace Bookify.PL.Mapping
{
 
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                // User
                CreateMap<ApplicationUser, UserDto>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id.ToString()))
                .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.FirstName + " " + s.LastName));


                // Booking
                CreateMap<CreateBookingDto, Booking>();
                CreateMap<Booking, BookingDto>()
                .ForMember(d => d.CheckIn, opt => opt.MapFrom(s => s.CheckInDate))
                .ForMember(d => d.CheckOut, opt => opt.MapFrom(s => s.CheckOutDate))
                .ForMember(d => d.RoomNumber, opt => opt.MapFrom(s => s.Room.RoomNumber));


                // Room / RoomType
                CreateMap<CreateRoomDto, Room>();
                CreateMap<Room, RoomDto>();
                CreateMap<CreateRoomTypeDto, RoomType>();
                CreateMap<RoomType, RoomTypeDto>();


                // Payment
                CreateMap<CreatePaymentDto, Payment>();
                CreateMap<Payment, PaymentDto>();
            }
        }
    
}
