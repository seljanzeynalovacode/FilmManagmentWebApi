using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using FilmRejissorProject.Services.Interfaces;

namespace FilmRejissorProject.Services
{
    public class ActorService : IActorService
    {
        private readonly IActorRepostory _actorRepostory;
        private readonly IActorMapper _actorMapper;

        public ActorService(IActorRepostory actorRepostory, IActorMapper actorMapper)
        {
            _actorRepostory = actorRepostory;
            _actorMapper = actorMapper;
        }

        public async Task<ActorReadDto> CreateActorAsync(ActorCreateDto actorCreateDto)
        {
            var actor = _actorMapper.MapToModel(actorCreateDto);
            var createdActor = await _actorRepostory.CreateActorAsync(actor);
            return _actorMapper.MapToReadDto(createdActor);
        }

        public async Task<bool> DeleteActorAsync(int id)
        {
            return await _actorRepostory.DeleteActorAsync(id);
        }

        public async Task<IEnumerable<ActorReadDto>> GetAllActorsAsync()
        {
            var actors = await _actorRepostory.GetAllActorsAsync();
            return _actorMapper.MapToReadDtoList(actors.ToList());
        }

        public async Task<ActorReadDto> GetActorByIdAsync(int id)
        {
            var actor = await _actorRepostory.GetActorByIdAsync(id);
            return _actorMapper.MapToReadDto(actor);
        }

        public async Task<ActorReadDto> UpdateActorAsync(int id, ActorCreateDto actorCreateDto)
        {
            var actor = _actorMapper.MapToModel(actorCreateDto);
            actor.Id = id;
            var updatedActor = await _actorRepostory.UpdateActorAsync(actor);
            if (updatedActor == null)
            {
                return null;
            }
            return _actorMapper.MapToReadDto(updatedActor);
        }
    }
}
