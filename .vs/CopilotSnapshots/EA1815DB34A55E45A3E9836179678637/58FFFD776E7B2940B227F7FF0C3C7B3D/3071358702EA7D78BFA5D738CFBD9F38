using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FilmRejissorProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmsController : ControllerBase
    {
        private readonly IFilmRepostory _filmRepostory;
        private readonly IFilmMapper _filmMapper;

        public FilmsController(IFilmRepostory filmRepostory, IFilmMapper filmMapper)
        {
            _filmRepostory = filmRepostory;
            _filmMapper = filmMapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFilms()
        {
            var films = await _filmRepostory.GetAllFilmsAsync();
            var filmReadDtos = _filmMapper.MapToReadDtoList(films.ToList());
            return Ok(filmReadDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFilmById(int id)
        {
            var film = await _filmRepostory.GetFilmByIdAsync(id);
            if (film == null)
            {
                return NotFound();
            }
            var filmReadDto = _filmMapper.MapToReadDto(film);
            return Ok(filmReadDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFilm(FilmCreateDto filmCreateDto)
        {
            var film = _filmMapper.MapToModel(filmCreateDto);

            var createdFilm = await _filmRepostory.CreateFilmAsync(film);
            var createdFilmReadDto = _filmMapper.MapToReadDto(createdFilm);
            return CreatedAtAction(nameof(GetFilmById), new { id = createdFilm.Id }, createdFilmReadDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFilm(int id, FilmCreateDto filmCreateDto)
        {
            var film = _filmMapper.MapToModel(filmCreateDto);
            film.Id = id;

            var updatedFilm = await _filmRepostory.UpdateFilmAsync(film);
            if (updatedFilm == null)
            {
                return NotFound();
            }

            var updatedFilmReadDto = _filmMapper.MapToReadDto(updatedFilm);
            return Ok(updatedFilmReadDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilm(int id)
        {
            var isDeleted = await _filmRepostory.DeleteFilmAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}