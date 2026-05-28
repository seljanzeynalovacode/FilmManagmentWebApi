using FilmRejissorProject.Dtos;

namespace FilmRejissorProject.Services.Interfaces
{
    public interface IFilmService
    {
        Task<IEnumerable<FilmReadDto>> GetAllFilmsAsync();
        Task<FilmReadDto> GetFilmByIdAsync(int id);
        Task<FilmReadDto> CreateFilmAsync(FilmCreateDto filmCreateDto);
        Task<FilmReadDto> UpdateFilmAsync(int id, FilmCreateDto filmCreateDto);
        Task<bool> DeleteFilmAsync(int id);
    }
}
