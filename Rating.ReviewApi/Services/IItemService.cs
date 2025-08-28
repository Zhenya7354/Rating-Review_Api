using Rating.ReviewApi.Models;
using System.Runtime.CompilerServices;

namespace Rating.ReviewApi.Services
{
    public interface IItemService
    {
        public Task<double> CalculateAverageRatingAsync(Guid itemId);
        public Task<Item?> CreateItemAsync(ItemDto itemdto);
        public Task<Item?> UpdateItemAsync(string name, ItemDto itemDto);
    }
}
