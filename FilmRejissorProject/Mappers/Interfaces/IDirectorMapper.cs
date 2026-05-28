using FilmRejissorProject.Dtos;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers.Interfaces
{
    public interface IDirectorMapper
    {
        DirectorReadDto MapToReadDto(Director director);
        IEnumerable<DirectorReadDto> MapToReadDtoList(IEnumerable<Director> directors);
        Director MapToModel(DirectorCreateDto directorCreateDto);
    }
}
