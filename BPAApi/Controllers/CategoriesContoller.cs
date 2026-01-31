using BPAApi.DAl;
using BPAApi.Entity;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;


namespace BPAApi.Controllers
{
    [ApiController]
    //  http://localhost:5035/api/Categories

    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        // get post delete update(put/patch) 

        public readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categories = await _context.Categories.ToListAsync();
        
            return StatusCode(StatusCodes.Status200OK, categories);
        }
        

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
            if (category == null)
            {
                return NotFound();
            } 

            return StatusCode(StatusCodes.Status200OK, category);
        }   

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();  

            return StatusCode(StatusCodes.Status201Created, category);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
             if(id==null || id < 1)
            {
                return BadRequest();
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
            if (category == null)
            {
                return NotFound();
            } 

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
         
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,string name)
        {
              if(id==null || id < 1)
            {
                return BadRequest();
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
            if (category == null)
            {
                return NotFound();
            }

            category.Name = name;

            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}