using System.Net.Http.Json;
using Shared.DTOS;
using Shared.Interfaces;

namespace Client.Repositories;

public class RegistroHttpClientRepository : IRegistroRepository
{
    private readonly HttpClient _http;
    public RegistroHttpClientRepository(HttpClient http) => _http = http;

    public async Task<List<RegistroDataDto>> ObterTodosAsync()
        => await _http.GetFromJsonAsync<List<RegistroDataDto>>("api/dados") ?? new();
}