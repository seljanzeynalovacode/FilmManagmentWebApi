using FilmRejissorProject.Models;

namespace FilmRejissorProject.Repostories.Interfaces
{
    public interface IReviewRepostory
    {
        public Task<IEnumerable<Review>> GetAllReviewsAsync();
        public Task<Review> GetReviewByIdAsync(int id);
        public Task<Review> CreateReviewAsync(Review review);
        public Task<Review> UpdateReviewAsync(Review review);
        public Task<bool> DeleteReviewAsync(int id);

    }
}
