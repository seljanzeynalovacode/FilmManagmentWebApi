using FilmRejissorProject.Models;

namespace FilmRejissorProject.Repostories.Interfaces
{
    public interface IActorRepostory
    {
        public Task<IEnumerable<Actor>> GetAllActorsAsync();
        public Task<Actor> GetActorByIdAsync(int id);
        public Task<Actor> CreateActorAsync(Actor actor);
        public Task<Actor> UpdateActorAsync(Actor actor);
        public Task<bool> DeleteActorAsync(int id);
    }
}
