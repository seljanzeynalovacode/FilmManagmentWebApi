using FilmRejissorProject.Data;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmRejissorProject.Repostories
{
    public class ActorRepostory : IActorRepostory
    {
        private readonly AppDbContent _context;
        public ActorRepostory(AppDbContent context)
        {
            _context = context;
        }

        public async Task<Actor> CreateActorAsync(Actor actor)
        {
            await _context.AddAsync(actor);
            await _context.SaveChangesAsync();
            return actor;
        }

        public async Task<bool> DeleteActorAsync(int id)
        {
           var existingActor = await _context.Actors.FindAsync(id);
            if (existingActor == null)
            {
                return false;
            }
            _context.Actors.Remove(existingActor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Actor> GetActorByIdAsync(int id)
        {
           var actor = await _context.Actors.FindAsync(id);
            return actor;
        }

        public async Task<IEnumerable<Actor>> GetAllActorsAsync()
        {
            var actors = await _context.Actors.ToListAsync();
            return actors;
        }

        public async Task<Actor> UpdateActorAsync(Actor actor)
        {
            var existingActor = await _context.Actors.FindAsync(actor.Id);
            if (existingActor == null)
            {
                return null;
            }
            existingActor.Name = actor.Name;
            existingActor.Surname = actor.Surname;
            existingActor.BirthDate = actor.BirthDate;

            await _context.SaveChangesAsync();
            return existingActor;
        }
    }
}
