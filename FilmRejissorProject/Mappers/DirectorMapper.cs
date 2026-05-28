using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers
{
    public class DirectorMapper : IDirectorMapper
    {
        public DirectorReadDto MapToReadDto(Director director)
        {
            if (director == null)
                return null;

            return new DirectorReadDto
            {
                Id = director.Id,
                Name = director.Name,
                Surname = director.Surname,
                BirthDate = director.BirthDate,
                Biography = director.Biography
            };
        }

        public IEnumerable<DirectorReadDto> MapToReadDtoList(IEnumerable<Director> directors)
        {
            return directors.Select(MapToReadDto).ToList();
        }

        public Director MapToModel(DirectorCreateDto directorCreateDto)
        {
            if (directorCreateDto == null)
                return null;

            return new Director
            {
                Name = directorCreateDto.Name,
                Surname = directorCreateDto.Surname,
                BirthDate = directorCreateDto.BirthDate,
                Biography = directorCreateDto.Biography
            };
        }
    }
}
