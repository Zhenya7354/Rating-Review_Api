using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rating.ReviewApi.Data;
using Rating.ReviewApi.Models;
using Rating.ReviewApi.Services;

namespace Rating.ReviewApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController(RatingDbContext context,IItemService itemService) : ControllerBase
    {
        private readonly RatingDbContext _context = context;
        [HttpGet]
        public async Task<ActionResult<List<Item>>> GetItems()
        {
            return Ok(await _context.items.Include(i => i.Reviews).ToListAsync());
        }
        [HttpGet("{name}")]
        public async Task<ActionResult<Item>> GetItemByName(string name)
        {
            var item = await _context.items.Include(i => i.Reviews).FirstOrDefaultAsync(i => i.Name.ToLower() == name.ToLower());
            if(item is null) return NotFound("Item not found.");
            return Ok(item);
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Item>> AddItem(ItemDto itemdto)
        {
            
            var item = await itemService.CreateItemAsync(itemdto);
            if (item is null) return BadRequest("Item already exists.");
            _context.items.Add(item);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetItemByName), new { name = item.Name }, item);
        }
        [Authorize]
        [HttpPut("{name}")]
        public async Task<IActionResult> UpdateItem(string name, ItemDto itemDto)
        {
            var item = await itemService.UpdateItemAsync(name, itemDto);
            if (item is null) return NotFound("Item not found.");
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [Authorize]
        [HttpDelete("{name}")]
        public async Task<IActionResult> DeleteItem(string name)
        {
            var item = await _context.items.FirstOrDefaultAsync(i => i.Name.ToLower() == name.ToLower());
            if (item is null) return NotFound("Item not found.");
            _context.items.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
