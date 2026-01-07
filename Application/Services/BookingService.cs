using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;
using Application.DTOs;

namespace Application.Services
{
    public class BookingService : IBookingService
    {
        public Task Create(CreateBooking data)
        {
            return Task.CompletedTask;
        }
    }
}
