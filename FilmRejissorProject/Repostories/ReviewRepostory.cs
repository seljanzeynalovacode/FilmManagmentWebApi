using FilmRejissorProject.Data;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmRejissorProject.Repostories
{
    public class ReviewRepostory : IReviewRepostory
    {
        private readonly AppDbContent _context;
        public ReviewRepostory(AppDbContent context)
        {
            _context = context;
        }
        public async Task<Review> CreateReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            var existingReview = await _context.Reviews.FindAsync(id);
            if (existingReview == null) 
            { 
                return false;
            }
            _context.Reviews.Remove(existingReview);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _context.Reviews.ToListAsync();
        }

        public async Task<Review> GetReviewByIdAsync(int id)
        {
            return await _context.Reviews.FindAsync(id);
        }

        public async Task<Review> UpdateReviewAsync(Review review)
        {
            var existingReview = await _context.Reviews.FindAsync(review.Id);
            if (existingReview == null) 
            { 
                return null;
            }
            existingReview.ReviewerName = review.ReviewerName;
            existingReview.Comment = review.Comment;
            existingReview.Rating = review.Rating;

            await _context.SaveChangesAsync();
            return existingReview;
        }
    }
}
