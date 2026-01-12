using Shared.DTOS;

namespace Shared.Interfaces;

public interface IRegistroRepository
{
    Task<List<RegistroDataDto>> ObterTodosAsync();
}