using FilmRejissorProject.Dtos;
using FilmRejissorProject.Models;

namespace FilmRejissorProject.Mappers.Interfaces
{
    public interface IReviewMapper
    {
        ReviewReadDto MapToReadDto(Review review);
        List<ReviewReadDto> MapToReadDtoList(List<Review> reviews);
        Review MapToModel(ReviewCreateDto reviewCreateDto);
    }
}
