using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.Models;
using api.Mappers;
using api.Dtos.Booking;
using api.Interfaces;

namespace api.Controllers
{
    [Route("api/booking")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingRepository _bookingRepository;
        public BookingController(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            
            var bookingModel = bookings.Select(s => s.ToBookingDto());

            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking.ToBookingDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookingRequestDto bookingDto)
        {
            var bookingModel = bookingDto.ToBookingFromCreateDTO();

            await _bookingRepository.CreateAsync(bookingModel);

            return CreatedAtAction(nameof(GetById), new { id = bookingModel.Id }, bookingModel.ToBookingDto());
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateBookingRequestDto bookingDto)
        {
            var bookingModel = await _bookingRepository.UpdateAsync(id, bookingDto);

            if (bookingModel == null)
            {
                return NotFound();
            }

            return Ok(bookingModel.ToBookingDto());
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var bookingModel = await _bookingRepository.DeleteAsync(id);

            if (bookingModel == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}