using VikingsValhalla.Client.Models;

namespace VikingsValhalla.Client.Services;

public interface IVikingService
{
    Task<List<Viking>> GetAllAsync();
    Task<Viking?> GetByIdAsync(int id);
    Task<Viking?> CreateAsync(Viking viking);
    Task<Viking?> UpdateAsync(int id, Viking viking);
    Task<bool> DeleteAsync(int id);
    string? GetLastError();
}