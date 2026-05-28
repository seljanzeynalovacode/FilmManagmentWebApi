using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using FilmRejissorProject.Services.Interfaces;

namespace FilmRejissorProject.Services
{
    public class FilmService : IFilmService
    {
        private readonly IFilmRepostory _filmRepostory;
        private readonly IFilmMapper _mapper;

        public FilmService(IFilmRepostory filmRepostory, IFilmMapper mapper)
        {
            _filmRepostory = filmRepostory;
            _mapper = mapper;
        }

        public async Task<FilmReadDto> CreateFilmAsync(FilmCreateDto filmCreateDto)
        {
            // 1. DTO-nu Modelə çeviririk
            var film = _mapper.MapToModel(filmCreateDto);

            var createdFilm = await _filmRepostory.CreateFilmAsync(film);

            // 2. Yaradılan Modeli ReadDto-ya çeviririk
            return _mapper.MapToReadDto(createdFilm);
        }

        public async Task<bool> DeleteFilmAsync(int id)
        {
            var deletedFilm = await _filmRepostory.DeleteFilmAsync(id);
            return deletedFilm;
        }

        public async Task<IEnumerable<FilmReadDto>> GetAllFilmsAsync()
        {
            var films = await _filmRepostory.GetAllFilmsAsync();
            return _mapper.MapToReadDtoList(films.ToList());
        }

        public async Task<FilmReadDto> GetFilmByIdAsync(int id)
        {
            var film = await _filmRepostory.GetFilmByIdAsync(id);
            if (film == null)
            {
                return null;
            }

            // 4. Tapılan tək Modeli ReadDto-ya çeviririk
            return _mapper.MapToReadDto(film);
        }

        public async Task<FilmReadDto> UpdateFilmAsync(int id, FilmCreateDto filmCreateDto)
        {
            var film = _mapper.MapToModel(filmCreateDto);
            film.Id = id;

            var updatedFilm = await _filmRepostory.UpdateFilmAsync(film);
            if (updatedFilm == null)
            {
                return null;
            }

            return _mapper.MapToReadDto(updatedFilm);
        }
    }
}