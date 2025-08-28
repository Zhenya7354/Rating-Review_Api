using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rating.ReviewApi.Data;
using Rating.ReviewApi.Models;
using Rating.ReviewApi.Services;
using System.Security.Claims;

namespace Rating.ReviewApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController(RatingDbContext context, IItemService itemService): ControllerBase
    {
        private readonly RatingDbContext _context = context;
        [HttpGet("GetAllForUser")]
        public async Task<ActionResult<List<Review>>> GetAllReviewsForCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null) return Forbid();
            var reviews = await _context.reviews.Where(r => r.User.Id.ToString() == userId).ToListAsync();
            return Ok(reviews);
        }
        [HttpPost("Add/{itemName}")]
        public async Task<ActionResult<Review>> AddReview(string itemName, ReviewDto reviewDto)
        {
            var item = await _context.items.FirstOrDefaultAsync(i => i.Name.ToLower() == itemName.ToLower());
            if (item is null) return NotFound("Item not found.");
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _context.users.FirstOrDefaultAsync(u => u.Id.ToString() == userId);
            if (user is null)
            {
                return Forbid();
            }
            var review = new Review
            {
                Content = reviewDto.Content,
                Rating = reviewDto.Rating,
                CreatedAt = DateTime.UtcNow,
                User = user,
                Item = item
            };
            if (review is null) return BadRequest();
            item.AverageRating = await itemService.CalculateAverageRatingAsync(item.Id);
            _context.reviews.Add(review);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(AddReview), new { Content = review.Content }, review);
        }
        [HttpPut("Update/{reviewId}")]
        public async Task<IActionResult> UpdateReview(Guid reviewId, ReviewDto reviewDto)
        {
            var review = await _context.reviews.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == reviewId);
            if (review is null) return NotFound("Review not found.");
            var item = await _context.items.FirstOrDefaultAsync(i => i.Id == review.ItemId);
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (review.User.Id.ToString() != userId)
            {
                return Forbid();
            }
            review.Content = reviewDto.Content;
            review.Rating = reviewDto.Rating;
            item.AverageRating = await itemService.CalculateAverageRatingAsync(item.Id);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("Delete/{reviewId}")]
        public async Task<IActionResult> DeleteReview(Guid reviewId)
        {
            var review = await _context.reviews.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == reviewId);
            if (review is null) return NotFound("Review not found.");
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (review.User.Id.ToString() != userId)
            {
                return Forbid();
            }
            _context.reviews.Remove(review);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
