using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Booking;
using api.Models;

namespace api.Mappers
{
    public static class BookingMappers
    {
        public static BookingDto ToBookingDto(this Booking bookingModel)
        {
            return new BookingDto
            {
                Id = bookingModel.Id,
                Type = bookingModel.Type,
                Title = bookingModel.Title,
                StartDate = bookingModel.StartDate,
                EndDate = bookingModel.EndDate,
                Price = bookingModel.Price
            };
        }

        public static Booking ToBookingFromCreateDTO(this CreateBookingRequestDto bookingRequestDto)
        {
            return new Booking
            {
                Type = bookingRequestDto.Type,
                Title = bookingRequestDto.Title,
                StartDate = bookingRequestDto.StartDate,
                EndDate = bookingRequestDto.EndDate,
                Price = bookingRequestDto.Price
            };
        }
    }
}