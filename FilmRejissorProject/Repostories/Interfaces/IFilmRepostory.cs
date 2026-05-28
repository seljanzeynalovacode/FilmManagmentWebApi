using FilmRejissorProject.Models;

namespace FilmRejissorProject.Repostories.Interfaces
{
    public interface IFilmRepostory
    {
        public Task<IEnumerable<Film>> GetAllFilmsAsync();
        public Task<Film> GetFilmByIdAsync(int id);
        public Task<Film> CreateFilmAsync(Film film);
        public Task<Film> UpdateFilmAsync(Film film);
        public Task<bool> DeleteFilmAsync(int id);

    }
}
