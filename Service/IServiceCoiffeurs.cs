namespace coif.Service;

using coif.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IServiceCoiffeurs
{
    Task<List<CoiffeurDto>> GetAllCoiffeursAsync();
    Task<CoiffeurDto?> GetCoiffeurByIdAsync(int id);
    Task<CoiffeurDto> CreateCoiffeurAsync(CreateCoiffeurDto newCoiffeur);
    Task<CoiffeurDto> UpdateCoiffeurAsync(int id, UpdatedCoiffeurDto updatedCoiffeur);
    Task DeleteCoiffeurAsync(int id);
}



