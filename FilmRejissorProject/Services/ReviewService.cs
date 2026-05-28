using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using FilmRejissorProject.Services.Interfaces;

namespace FilmRejissorProject.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepostory _reviewRepostory;
        private readonly IReviewMapper _reviewMapper;

        public ReviewService(IReviewRepostory reviewRepostory, IReviewMapper reviewMapper)
        {
            _reviewRepostory = reviewRepostory;
            _reviewMapper = reviewMapper;
        }

        public async Task<ReviewReadDto> CreateReviewAsync(ReviewCreateDto reviewCreateDto)
        {
            var review = _reviewMapper.MapToModel(reviewCreateDto);
            var createdReview = await _reviewRepostory.CreateReviewAsync(review);
            return _reviewMapper.MapToReadDto(createdReview);
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            return await _reviewRepostory.DeleteReviewAsync(id);
        }

        public async Task<IEnumerable<ReviewReadDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepostory.GetAllReviewsAsync();
            return _reviewMapper.MapToReadDtoList(reviews.ToList());
        }

        public async Task<ReviewReadDto> GetReviewByIdAsync(int id)
        {
            var review = await _reviewRepostory.GetReviewByIdAsync(id);
            return _reviewMapper.MapToReadDto(review);
        }

        public async Task<ReviewReadDto> UpdateReviewAsync(int id, ReviewCreateDto reviewCreateDto)
        {
            var review = _reviewMapper.MapToModel(reviewCreateDto);
            review.Id = id;
            var updatedReview = await _reviewRepostory.UpdateReviewAsync(review);
            if (updatedReview == null)
            {
                return null;
            }
            return _reviewMapper.MapToReadDto(updatedReview);
        }
    }
}
