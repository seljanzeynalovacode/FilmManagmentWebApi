using FilmRejissorProject.Dtos;

namespace FilmRejissorProject.Services.Interfaces
{
    public interface IActorService
    {
        Task<IEnumerable<ActorReadDto>> GetAllActorsAsync();
        Task<ActorReadDto> GetActorByIdAsync(int id);
        Task<ActorReadDto> CreateActorAsync(ActorCreateDto actorCreateDto);
        Task<ActorReadDto> UpdateActorAsync(int id, ActorCreateDto actorCreateDto);
        Task<bool> DeleteActorAsync(int id);
    }
}
