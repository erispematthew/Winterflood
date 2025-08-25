using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using api.Interfaces;
using api.Data;
using api.Models;
using api.Dtos.Booking;


namespace api.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly BookingDBContext _context;

        public BookingRepository(BookingDBContext context)
        {
            _context = context;
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _context.Bookings.ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }

        public async Task<Booking> CreateAsync(Booking bookingModel)
        {
            await _context.Bookings.AddAsync(bookingModel);
            await _context.SaveChangesAsync();
            return bookingModel;
        }

        public async Task<Booking?> DeleteAsync(int id)
        {
            var bookingModel = await _context.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (bookingModel == null)
            {
                return null;
            }

            _context.Bookings.Remove(bookingModel);
            await _context.SaveChangesAsync();

            return bookingModel;
        }

        public async Task<Booking?> UpdateAsync(int id, UpdateBookingRequestDto bookingDto)
        {
            var existingBooking = await _context.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (existingBooking == null)
            {
                return null;
            }

            existingBooking.Type = bookingDto.Type;
            existingBooking.Title = bookingDto.Title;
            existingBooking.StartDate = bookingDto.StartDate;
            existingBooking.EndDate = bookingDto.EndDate;
            existingBooking.Price = bookingDto.Price;

            await _context.SaveChangesAsync();
            return existingBooking;
        }
    }
}