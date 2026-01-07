using Domain.Entities;

namespace Infrastructure.Repositories;

public class BookingRepository
{
    public Task Add(Booking booking)
    {
        return Task.CompletedTask;
    }
}
