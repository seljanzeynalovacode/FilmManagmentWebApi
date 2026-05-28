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
    public class DirectorsController : ControllerBase
    {
        private readonly IDirectorRepostory _directorRepostory;
        private readonly IDirectorMapper _directorMapper;

        public DirectorsController(IDirectorRepostory directorRepostory, IDirectorMapper directorMapper)
        {
            _directorRepostory = directorRepostory;
            _directorMapper = directorMapper;
        }

        // 1. GET ALL: Geriyə ID-si olan ReadDto siyahısı qaytarır
        [HttpGet]
        public async Task<IActionResult> GetAllDirectors()
        {
            var directors = await _directorRepostory.GetAllDirectorsAsync();
            var directorReadDtos = _directorMapper.MapToReadDtoList(directors);
            return Ok(directorReadDtos);
        }

        // 2. GET BY ID: Geriyə tək bir ReadDto qaytarır (ID-li)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDirectorById(int id)
        {
            var director = await _directorRepostory.GetDirectorByIdAsync(id);
            if (director == null)
            {
                return NotFound();
            }
            var directorReadDto = _directorMapper.MapToReadDto(director);
            return Ok(directorReadDto);
        }

        // 3. POST (Create): Kənardan ID-siz CreateDto qəbul edir, amma geriyə ID-li ReadDto qaytarır
        [HttpPost]
        public async Task<IActionResult> CreateDirector(DirectorCreateDto directorCreateDto)
        {
            // CreateDto-nu modelə çeviririk (Id avtomatik 0 olur)
            var director = _directorMapper.MapToModel(directorCreateDto);

            var createdDirector = await _directorRepostory.CreateDirectorAsync(director);

            // Bazadan ID-si dolmuş şəkildə gələn modeli ReadDto-ya çeviririk ki, ekranda ID görüksün
            var createdDirectorReadDto = _directorMapper.MapToReadDto(createdDirector);

            return CreatedAtAction(nameof(GetDirectorById), new { id = createdDirector.Id }, createdDirectorReadDto);
        }

        // 4. PUT (Update): Yeniləmə zamanı da CreateDto istifadə edə bilərsiniz (çünki Id URL-dən gəlir)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDirector(int id, DirectorCreateDto directorCreateDto)
        {
            var director = _directorMapper.MapToModel(directorCreateDto);
            director.Id = id; // URL-dən gələn ID-ni modelə mənimsədirik

            var updatedDirector = await _directorRepostory.UpdateDirectorAsync(director);
            if (updatedDirector == null)
            {
                return NotFound();
            }

            var updatedDirectorReadDto = _directorMapper.MapToReadDto(updatedDirector);
            return Ok(updatedDirectorReadDto);
        }

        // 5. DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDirector(int id)
        {
            var isDeleted = await _directorRepostory.DeleteDirectorAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}