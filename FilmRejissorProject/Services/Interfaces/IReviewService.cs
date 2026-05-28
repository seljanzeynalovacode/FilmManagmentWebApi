using FilmRejissorProject.Dtos;

namespace FilmRejissorProject.Services.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewReadDto>> GetAllReviewsAsync();
        Task<ReviewReadDto> GetReviewByIdAsync(int id);
        Task<ReviewReadDto> CreateReviewAsync(ReviewCreateDto reviewCreateDto);
        Task<ReviewReadDto> UpdateReviewAsync(int id, ReviewCreateDto reviewCreateDto);
        Task<bool> DeleteReviewAsync(int id);
    }
}
