using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

public class RoomService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetRooms()
    {
        return repository.GetRooms()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }
}
