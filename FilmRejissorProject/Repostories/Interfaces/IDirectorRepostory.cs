using FilmRejissorProject.Models;

namespace FilmRejissorProject.Repostories.Interfaces
{
    public interface IDirectorRepostory
    {
        public Task<IEnumerable<Director>> GetAllDirectorsAsync();
        public Task<Director> GetDirectorByIdAsync(int id);
        public Task<Director> CreateDirectorAsync(Director director);
        public Task<Director> UpdateDirectorAsync(Director director);
        public Task<bool> DeleteDirectorAsync(int id);
    }
}
