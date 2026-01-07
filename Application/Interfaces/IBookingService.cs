using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IBookingService
    {
        Task Create(CreateBooking data);
    }
}
