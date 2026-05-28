using FilmRejissorProject.Data;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmRejissorProject.Repostories
{
    public class DirectorRepostory : IDirectorRepostory
    {
        private readonly AppDbContent _context;
        public DirectorRepostory(AppDbContent context)
        {
            _context = context;
        }
        public async Task<Director> CreateDirectorAsync(Director director)
        {
            await _context.Directors.AddAsync(director);
            await _context.SaveChangesAsync();
            return director;

        }

        public async Task<bool> DeleteDirectorAsync(int id)
        {
           var existingDirector = await _context.Directors.FindAsync(id);
            if (existingDirector == null)
            {
                return false;
            }
            _context.Directors.Remove(existingDirector);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Director>> GetAllDirectorsAsync()
        {
            var directors = await _context.Directors.ToListAsync();
            return directors;
        }

        public async Task<Director> GetDirectorByIdAsync(int id)
        {
            var director = await _context.Directors.FindAsync(id);
            return director;
        }

        public async Task<Director> UpdateDirectorAsync(Director director)
        {
            var existingDirector = await _context.Directors.FindAsync(director.Id);
            if (existingDirector == null)
            {
                return null;
            }
            existingDirector.Name = director.Name;
            existingDirector.Surname = director.Surname; 
            existingDirector.Biography = director.Biography;

            await _context.SaveChangesAsync();
            return existingDirector;
        }

    }
}
