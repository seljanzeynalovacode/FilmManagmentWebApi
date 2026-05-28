using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers
{
    public class FilmMapper : IFilmMapper
    {
        public FilmReadDto MapToReadDto(Film film)
        {
            if (film == null) return null;

            return new FilmReadDto
            {
                Id = film.Id,
                Name = film.Name,
                Genre = film.Genre,
                Date = film.Date,
                DirectorId = film.DirectorId,

                // Sənin aglına gələn o maraxlı ideyanın kod hissəsi bura yazılır:
                // Əgər film.Director null deyilsə ad/soyadı götür, null-dursa "Bilinmir" yaz ki, proqram çökməsin.
                DirectorName = film.Director != null ? film.Director.Name : "Bilinmir",
                DirectorSurname = film.Director != null ? film.Director.Surname : "Bilinmir"
            };
        }


        public Film MapToModel(FilmCreateDto createDto)
        {
            if (createDto == null) return null;

            return new Film
            {
                Name = createDto.Name,
                Genre = createDto.Genre,
                Date = createDto.Date,
                DirectorId = createDto.DirectorId
            };
        }

        public IEnumerable<FilmReadDto> MapToReadDtoList(IEnumerable<Film> films)
        {
            if (films == null) return new List<FilmReadDto>();

            // Yuxarıdakı təkli metodu siyahı üçün dövrə salırıq
            return films.Select(f => MapToReadDto(f)).ToList();
        }
    }
}