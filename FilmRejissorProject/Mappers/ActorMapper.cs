using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers
{
    public class ActorMapper : IActorMapper
    {
        public ActorReadDto MapToReadDto(Actor actor)
        {
            if (actor == null) return null;

            return new ActorReadDto
            {
                Id = actor.Id,
                Name = actor.Name,
                Surname = actor.Surname,
                BirthDate = actor.BirthDate
            };
        }

        public List<ActorReadDto> MapToReadDtoList(List<Actor> actors)
        {
            if (actors == null) return new List<ActorReadDto>();

            return actors.Select(a => MapToReadDto(a)).ToList();
        }

        public Actor MapToModel(ActorCreateDto actorCreateDto)
        {
            if (actorCreateDto == null) return null;

            return new Actor
            {
                Name = actorCreateDto.Name,
                Surname = actorCreateDto.Surname,
                BirthDate = actorCreateDto.BirthDate
            };
        }
    }
}
