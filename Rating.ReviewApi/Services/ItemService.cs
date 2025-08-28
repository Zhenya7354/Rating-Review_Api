
using Microsoft.EntityFrameworkCore;
using Rating.ReviewApi.Data;
using Rating.ReviewApi.Models;

namespace Rating.ReviewApi.Services
{
    public class ItemService(RatingDbContext context) : IItemService
    {
        public async Task<double> CalculateAverageRatingAsync(Guid itemId)
        {
            var averageRating = await context.reviews.Where(r => r.ItemId == itemId).AverageAsync(r => r.Rating);
            return averageRating;
        }

        public async Task<Item?> CreateItemAsync(ItemDto itemdto)
        {
            if (await context.items.AnyAsync(i => i.Name.ToLower() == itemdto.Name.ToLower())) return null;
            var item = new Item
            {
                Name = itemdto.Name,
                Description = itemdto.Description,
                Category = itemdto.Category
            };
            if (item is null) return null;
            return item;
        }

        public async Task<Item?> UpdateItemAsync(string name, ItemDto itemDto)
        {
            var item = await context.items.FirstOrDefaultAsync(i => i.Name.ToLower() == name.ToLower());
            if (item is null) return null;
            item.Name = itemDto.Name;
            item.Description = itemDto.Description;
            item.Category = itemDto.Category;
            return item;
        }
    }
}
