using FilmRejissorProject.Dtos;
using FilmRejissorProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FilmRejissorProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // 1. GET ALL: Returns list of ReviewReadDto with ID
        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var reviewReadDtos = await _reviewService.GetAllReviewsAsync();
            return Ok(reviewReadDtos);
        }

        // 2. GET BY ID: Returns single ReviewReadDto with ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var reviewReadDto = await _reviewService.GetReviewByIdAsync(id);
            if (reviewReadDto == null)
            {
                return NotFound();
            }
            return Ok(reviewReadDto);
        }

        // 3. POST (Create): Accepts ReviewCreateDto, returns ReviewReadDto with ID
        [HttpPost]
        public async Task<IActionResult> CreateReview(ReviewCreateDto reviewCreateDto)
        {
            var createdReviewReadDto = await _reviewService.CreateReviewAsync(reviewCreateDto);
            return CreatedAtAction(nameof(GetReviewById), new { id = createdReviewReadDto.Id }, createdReviewReadDto);
        }

        // 4. PUT (Update): Accepts ReviewCreateDto, returns ReviewReadDto with ID
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview(int id, ReviewCreateDto reviewCreateDto)
        {
            var updatedReviewReadDto = await _reviewService.UpdateReviewAsync(id, reviewCreateDto);
            if (updatedReviewReadDto == null)
            {
                return NotFound();
            }
            return Ok(updatedReviewReadDto);
        }

        // 5. DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var isDeleted = await _reviewService.DeleteReviewAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
