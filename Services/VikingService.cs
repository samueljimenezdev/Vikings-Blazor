using System.Net.Http.Json;
using VikingsValhalla.Client.Models;

namespace VikingsValhalla.Client.Services;

public class VikingService : IVikingService
{
    private readonly HttpClient _httpClient;
    private string? _lastError;

    public VikingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string? GetLastError() => _lastError;

    public async Task<List<Viking>> GetAllAsync()
    {
        try
        {
            _lastError = null;
            var vikings = await _httpClient.GetFromJsonAsync<List<Viking>>("api/vikings");
            return vikings ?? new List<Viking>();
        }
        catch (HttpRequestException ex)
        {
            _lastError = $"Error de red: {ex.Message}. Verifica que la API esté ejecutándose.";
            return new List<Viking>();
        }
        catch (Exception ex)
        {
            _lastError = $"Error inesperado: {ex.Message}";
            return new List<Viking>();
        }
    }

    public async Task<Viking?> GetByIdAsync(int id)
    {
        try
        {
            _lastError = null;
            return await _httpClient.GetFromJsonAsync<Viking>($"api/vikings/{id}");
        }
        catch (HttpRequestException ex)
        {
            _lastError = $"Error de red: {ex.Message}";
            return null;
        }
        catch (Exception ex)
        {
            _lastError = $"Error inesperado: {ex.Message}";
            return null;
        }
    }

    public async Task<Viking?> CreateAsync(Viking viking)
    {
        try
        {
            _lastError = null;
            var vikingData = new
            {
                viking.Nombre,
                viking.NumeroBatallasGanadas,
                viking.AniosServicio,
                viking.SacrificiosADioses,
                viking.HazañaEspecial,
                viking.ArmaFavorita,
                viking.NivelHonor,
                viking.CausaMuerteGloriosa,
                viking.CategoriaDios
            };
            var response = await _httpClient.PostAsJsonAsync("api/vikings", vikingData);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _lastError = $"Error al crear vikingo: {response.StatusCode}. {errorContent}";
                return null;
            }

            return await response.Content.ReadFromJsonAsync<Viking>();
        }
        catch (HttpRequestException ex)
        {
            _lastError = $"Error de red: {ex.Message}";
            return null;
        }
        catch (Exception ex)
        {
            _lastError = $"Error inesperado: {ex.Message}";
            return null;
        }
    }

    public async Task<Viking?> UpdateAsync(int id, Viking viking)
    {
        try
        {
            _lastError = null;
            var response = await _httpClient.PutAsJsonAsync($"api/vikings/{id}", viking);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _lastError = $"Error al actualizar vikingo: {response.StatusCode}. {errorContent}";
                return null;
            }

            return await response.Content.ReadFromJsonAsync<Viking>();
        }
        catch (HttpRequestException ex)
        {
            _lastError = $"Error de red: {ex.Message}";
            return null;
        }
        catch (Exception ex)
        {
            _lastError = $"Error inesperado: {ex.Message}";
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            _lastError = null;
            var response = await _httpClient.DeleteAsync($"api/vikings/{id}");
            
            if (!response.IsSuccessStatusCode)
            {
                _lastError = $"Error al eliminar vikingo: {response.StatusCode}";
                return false;
            }

            return true;
        }
        catch (HttpRequestException ex)
        {
            _lastError = $"Error de red: {ex.Message}";
            return false;
        }
        catch (Exception ex)
        {
            _lastError = $"Error inesperado: {ex.Message}";
            return false;
        }
    }
}