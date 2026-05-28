using FilmRejissorProject.Dtos;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers.Interfaces
{
    public interface IActorMapper
    {
        ActorReadDto MapToReadDto(Actor actor);
        List<ActorReadDto> MapToReadDtoList(List<Actor> actors);
        Actor MapToModel(ActorCreateDto actorCreateDto);
    }
}
