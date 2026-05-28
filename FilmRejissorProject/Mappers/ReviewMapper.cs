using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers
{
    public class ReviewMapper : IReviewMapper
    {
        public ReviewReadDto MapToReadDto(Review review)
        {
            if (review == null) return null;

            return new ReviewReadDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating,
                FilmId = review.FilmId
            };
        }

        public List<ReviewReadDto> MapToReadDtoList(List<Review> reviews)
        {
            if (reviews == null) return new List<ReviewReadDto>();

            return reviews.Select(r => MapToReadDto(r)).ToList();
        }

        public Review MapToModel(ReviewCreateDto reviewCreateDto)
        {
            if (reviewCreateDto == null) return null;

            return new Review
            {
                ReviewerName = reviewCreateDto.ReviewerName,
                Comment = reviewCreateDto.Comment,
                Rating = reviewCreateDto.Rating,
                FilmId = reviewCreateDto.FilmId,
                CreatedDate = DateTime.Now
            };
        }
    }
}
