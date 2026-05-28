using FilmRejissorProject.Dtos;

namespace FilmRejissorProject.Services.Interfaces
{
    public interface IDirectorService
    {
        Task<IEnumerable<DirectorReadDto>> GetAllDirectorsAsync();
        Task<DirectorReadDto> GetDirectorByIdAsync(int id);
        Task<DirectorReadDto> CreateDirectorAsync(DirectorCreateDto directorCreateDto);
        Task<DirectorReadDto> UpdateDirectorAsync(int id, DirectorCreateDto directorCreateDto);
        Task<bool> DeleteDirectorAsync(int id);
    }
}
