using FilmRejissorProject.Data;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmRejissorProject.Repostories
{
    public class FilmRepostory : IFilmRepostory
    {
        private readonly AppDbContent _context;
        public FilmRepostory(AppDbContent context)
        {
            _context = context;
        }

        public async Task<Film> CreateFilmAsync(Film film)
        {
            await _context.Films.AddAsync(film);
            await _context.SaveChangesAsync();
            return film;
        }

        public async Task<bool> DeleteFilmAsync(int id)
        {
            var existingFilm = await _context.Films.FindAsync(id);
            if (existingFilm == null)
            {
                return false;
            }
            _context.Films.Remove(existingFilm);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<IEnumerable<Film>> GetAllFilmsAsync()
        {
            // Include ile Director datasinda chekmek.
            var films = await _context.Films.Include(f => f.Director).ToListAsync();
            return films;
        }

        public async Task<Film> GetFilmByIdAsync(int id)
        {
            var film = await _context.Films.Include(f => f.Director).FirstOrDefaultAsync(f => f.Id == id);
            return film;
        }

        public async Task<Film> UpdateFilmAsync(Film film)
        {
            
            var existingFilm = await _context.Films.FindAsync(film.Id);
            if (existingFilm == null)
            {
                return null;
            }

            existingFilm.Name = film.Name;
            existingFilm.Genre = film.Genre;
            existingFilm.Date = film.Date;
            existingFilm.DirectorId = film.DirectorId;

            await _context.SaveChangesAsync();

            // Yeniləmə bitdi. Amma Controller-ə göndərməzdən əvvəl, 
            // yeni rejissorun adını-soyadını da bazadan yükləyirik (Explicit Loading) ki, 
            // ekranda rejissorun adı düzgün görüksün.
            await _context.Entry(existingFilm).Reference(f => f.Director).LoadAsync();

            return existingFilm;
        }
    }
}
