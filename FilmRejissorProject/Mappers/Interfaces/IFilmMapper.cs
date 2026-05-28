using FilmRejissorProject.Dtos;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers.Interfaces
{
    public interface IFilmMapper
    {
        FilmReadDto MapToReadDto(Film film);
        IEnumerable<FilmReadDto> MapToReadDtoList(IEnumerable<Film> films);
        Film MapToModel(FilmCreateDto filmCreateDto);
    }
}
