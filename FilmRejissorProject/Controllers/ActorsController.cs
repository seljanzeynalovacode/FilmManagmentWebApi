using FilmRejissorProject.Dtos;
using FilmRejissorProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FilmRejissorProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly IActorService _actorService;

        public ActorsController(IActorService actorService)
        {
            _actorService = actorService;
        }

        // 1. GET ALL: Returns list of ActorReadDto with ID
        [HttpGet]
        public async Task<IActionResult> GetAllActors()
        {
            var actorReadDtos = await _actorService.GetAllActorsAsync();
            return Ok(actorReadDtos);
        }

        // 2. GET BY ID: Returns single ActorReadDto with ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetActorById(int id)
        {
            var actorReadDto = await _actorService.GetActorByIdAsync(id);
            if (actorReadDto == null)
            {
                return NotFound();
            }
            return Ok(actorReadDto);
        }

        // 3. POST (Create): Accepts ActorCreateDto without ID, returns ActorReadDto with ID
        [HttpPost]
        public async Task<IActionResult> CreateActor(ActorCreateDto actorCreateDto)
        {
            var createdActorReadDto = await _actorService.CreateActorAsync(actorCreateDto);
            return CreatedAtAction(nameof(GetActorById), new { id = createdActorReadDto.Id }, createdActorReadDto);
        }

        // 4. PUT (Update): Accepts ActorCreateDto, returns ActorReadDto with ID
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateActor(int id, ActorCreateDto actorCreateDto)
        {
            var updatedActorReadDto = await _actorService.UpdateActorAsync(id, actorCreateDto);
            if (updatedActorReadDto == null)
            {
                return NotFound();
            }
            return Ok(updatedActorReadDto);
        }

        // 5. DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            var isDeleted = await _actorService.DeleteActorAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
